
Shader "TMP_selectiveBlurShader"
{
    Properties
    {
        [PerRendererData] _MainTex ("Font Atlas", 2D) = "white" {}

        _FaceColor ("Face Color", Color) = (1,1,1,1)

        _BlurRadius ("Blur Radius", Range(0, 8)) = 4

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15

        [HideInInspector] _ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;

            fixed4 _FaceColor;
            float _BlurRadius;
            float4 _ClipRect;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float4 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float blur : TEXCOORD1;
                float2 localPos : TEXCOORD2;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv.xy;

                // Custom marker stored in UV0.z
                o.blur = v.uv.z;

                o.color = v.color * _FaceColor;
                o.localPos = v.vertex.xy;

                return o;
            }

            // Convert an SDF sample into antialiased coverage.
            float Coverage(float2 uv, float aa)
            {
                float distance = tex2D(_MainTex, uv).a;

                return smoothstep(
                    0.5 - aa,
                    0.5 + aa,
                    distance
                );
            }

            // Nine-sample Gaussian-style blur.
            float BlurredCoverage(float2 uv, float aa)
            {
                float2 offset = _MainTex_TexelSize.xy * _BlurRadius;

                float result = 0;

                result += Coverage(uv, aa) * 4.0;

                result += Coverage(uv + float2(-offset.x, -offset.y), aa);
                result += Coverage(uv + float2(0, -offset.y), aa) * 2.0;
                result += Coverage(uv + float2(offset.x, -offset.y), aa);

                result += Coverage(uv + float2(-offset.x, 0), aa) * 2.0;
                result += Coverage(uv + float2(offset.x, 0), aa) * 2.0;

                result += Coverage(uv + float2(-offset.x, offset.y), aa);
                result += Coverage(uv + float2(0, offset.y), aa) * 2.0;
                result += Coverage(uv + float2(offset.x, offset.y), aa);

                return result / 16.0;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float center = tex2D(_MainTex, i.uv).a;

                float aa = max(fwidth(center) * 0.5, 0.001);

                float sharp = Coverage(i.uv, aa);
                float blurred = BlurredCoverage(i.uv, aa);

                float coverage = lerp(
                    sharp,
                    blurred,
                    saturate(i.blur)
                );

                fixed4 result = i.color;

                result.a *= coverage;

                #ifdef UNITY_UI_CLIP_RECT
                result.a *= UnityGet2DClipping(
                    i.localPos,
                    _ClipRect
                );
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(result.a - 0.001);
                #endif

                return result;
            }

            ENDCG
        }
    }
}
