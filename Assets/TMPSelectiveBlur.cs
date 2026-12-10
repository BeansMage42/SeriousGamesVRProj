
using UnityEngine;
using TMPro;
using System.Collections.Generic;

[RequireComponent(typeof(TMP_Text))]
public class TMPSelectiveBlur : MonoBehaviour
{
    [System.Serializable]
    public struct BlurRange
    {
        public int start;
        public int end;

        public BlurRange(int start, int end)
        {
            this.start = start;
            this.end = end;
        }
    }

    [SerializeField]
    private TMP_Text textComponent;

    private readonly List<BlurRange> blurRanges = new();

    private void Awake()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();

        textComponent.OnPreRenderText += ApplyBlurMarkers;
    }

    private void OnDisable()
    {
        if (textComponent != null)
            textComponent.OnPreRenderText -= ApplyBlurMarkers;
    }

    public void SetBlurRanges(List<BlurRange> ranges)
    {
        blurRanges.Clear();
        blurRanges.AddRange(ranges);

        textComponent.ForceMeshUpdate();
    }

    private void ApplyBlurMarkers(TMP_TextInfo textInfo)
    {
        // Reset every vertex marker.
        for (int m = 0; m < textInfo.materialCount; m++)
        {
            var meshInfo = textInfo.meshInfo[m];

            for (int i = 0; i < meshInfo.vertexCount; i++)
            {
                meshInfo.uvs0[i].z = 0;
            }
        }

        // Process each rendered character.
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo character = textInfo.characterInfo[i];

            if (!character.isVisible)
                continue;

            bool shouldBlur = false;

            foreach (BlurRange range in blurRanges)
            {
                if (character.index >= range.start &&
                    character.index < range.end)
                {
                    shouldBlur = true;
                    break;
                }
            }

            if (!shouldBlur)
                continue;

            int materialIndex = character.materialReferenceIndex;
            int vertexIndex = character.vertexIndex;

            var uvs = textInfo.meshInfo[materialIndex].uvs0;

            // Each character normally has four vertices.
            for (int v = 0; v < 4; v++)
            {
                uvs[vertexIndex + v].z = 1;
            }
        }

        textComponent.UpdateVertexData(
            TMP_VertexDataUpdateFlags.Uv0
        );
    }
}
