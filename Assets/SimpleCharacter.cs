using System;
using System.Collections.Generic;
using Lingotion.Thespeon.Core;
using Lingotion.Thespeon.Engine;
using Lingotion.Thespeon.Inputs;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.InferenceEngine;
using System.Linq;




#if UNITY_EDITOR
using Unity.Burst;
#endif


/// <summary>
/// A simple character controller that uses the Thespeon engine for real-time voice synthesis.
/// This example demonstrates the basic functionality of the Thespeon engine with some simple input annotations.
/// </summary>
[RequireComponent(typeof(ThespeonComponent))]
[RequireComponent(typeof(AudioSource))]
public class SimpleCharacter : MonoBehaviour
{
    private ThespeonComponent engine;
    private AudioSource audioSource;
    private List<float> audioData = new();
    private AudioClip audioClip;
    public ThespeonCharacterAsset characterAsset;
    public List<ThespeonInputSegment> segments = new List<ThespeonInputSegment>();
     private InferenceConfigOverride configOverride = new()
    {
        // Use exclusively CPU for inference
        PreferredBackendType = BackendType.CPU,
        // Allow Thespeon 4ms per frame. Larger values mean faster synthesis, but more time consumption per frame.
        // Very small values may cause stuttering if the audio is streamed directly to the AudioClip.
        TargetBudgetTime = 0.01,
        // Set target frame rate to 100 FPS. Thespeon will aim to stay within the target frame time even if it means underutilizing the budget time.
        TargetFrameTime = 0.3,
        // Set the buffer size to 0.3 seconds of audio. This means that Thespeon will wait until 0.3 seconds of data is available before giving Character access to it.
        BufferSeconds = 0.3f,
        // Enable adaptive scheduling, which means that Thespeon will try to adjust its frame time usage over time based on real time metrics. (This is the default behavior)
        UseAdaptiveScheduling = true,
        // Set the threshold of the adaptive algorithm to 150% of the TargetFrameTime. Decreasing this potentially allows for a more stable FPS for high-end devices, especially in combination with a high number of MaxSkipLayers.
        OvershootMargin = 1.5f,
        // Allow Thespeon's adaptive algorithm to insert frame yields up to 25 times per subtask. Increasing this value potentially allows for a more stable FPS, but may introduce audio stutters if set too high.
        MaxSkipLayers = 25,
        // Set how verbose the logging should be during synthesis. In order of increasing verbosity: None, Error, Warning, Info, Debug.
        Verbosity = VerbosityLevel.Warning
    };


    private Queue<long> _markerIndices;
    private string[] _words;
    private int _currentWordIndex = -1;
    private int _currentSampleIndex = 0;
    private bool _isFirst = true;
    public Action finishProcessingDialogue;





    void Start()
    {
#if UNITY_EDITOR
        if (BurstCompiler.Options.EnableBurstDebug)
        {
            Debug.LogWarning("[Warning] Burst Native Debug Mode Compilation is ON; performance will be slower in Editor when running Thespeon on CPU.");
        }
#endif

        engine = GetComponent<ThespeonComponent>();
        // Connect callback when audio is received from Thespeon
        engine.OnAudioReceived += OnAudioPacketReceive;
        engine.OnSynthesisComplete += OnFinalPacketReceived;
        engine.OnAudioSampleRequestReceived += OnSampleRequestReceive;

        // Initialize audio data buffer
        audioData = new();
        _markerIndices = new();
        // Create a streaming audio clip for playback
        audioClip = AudioClip.Create("ThespeonClip", 1024, 1, 44100, true, OnAudioRead);
        // Start streaming audio from the clip
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;
        audioSource.loop = true;
        audioSource.Play();

        LingotionLogger.CurrentLevel = VerbosityLevel.Warning;
        if (characterAsset == null)
        {
            LingotionLogger.Warning("Assign a character asset in the Example Character inspector window if you want to use a specific character. \nYou will find the assets under Assets > Lingotion Thespeon > CharacterAssets.");
            characterAsset = ScriptableObject.CreateInstance<ThespeonCharacterAsset>();
            return;
        }

        engine.TryPreloadCharacter(characterAsset.characterName, characterAsset.moduleType);
        LingotionLogger.CurrentLevel = new InferenceConfig().Verbosity;
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
        {

        }
    }
    int iterator = 0;
    public void createnewdialogue(char[] totype)
    {
        string text = "";

        //_isFirst = true;

        //_markerIndices.Clear();
        _currentWordIndex = -1;

       // Func<string, string> addmarker = s => ControlCharacters.AudioSampleRequest + s;
        //string marked_text = string.Empty;
        segments.Clear();
        int bracket = 0;
        foreach (char c in totype)
        {
            if (c == '^')
            {
                print("inner loop segments at " + segments.Count);
                bracket++;
                //_words = text.Split(' ');
                if(bracket == 2)
                {
                    print(text + " 22222");
                   // marked_text = string.Join(" ", _words.Select(addmarker));
                   // segments.Add(new(marked_text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f} }, startLoudness: 0.1f, endLoudness:0.1f));
                    segments.Add(new(text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f} }, startLoudness: 0.1f, endLoudness:0.1f));
                    bracket = 0;
                    text = "";
                }
                else if (text.Length > 0)
                {
                    print(text + "11111111");
                   // marked_text = string.Join(" ", _words.Select(addmarker));
                   // segments.Add(new(marked_text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f } }, startLoudness: 1f));
                    segments.Add(new(text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f } }, startLoudness: 1f));
                    text = "";
                }
            }
            else
            {
                text += c;
            }
        }
        if (text.Length > 0)
        {
           // _words = text.Split(" ");
            //marked_text = string.Join(" ", _words.Select(addmarker));
            //segments.Add(new(marked_text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f } }, startLoudness: 1f));
            segments.Add(new(text, startEmotion: new() { { Emotion.Interest, 1f } }, endEmotion: new() { { Emotion.Interest, 1f } }, startLoudness: 1f));
            
        }
        ThespeonInput input = new(segments, characterAsset.characterName, characterAsset.moduleType);
        engine.Synthesize(input,configOverride: configOverride);
        print("end audio generation");
    }
    // Simply add the received data to the audio buffer. 
    void OnAudioPacketReceive(string sessionID, float[] data)
    {
        lock (audioData)
        {
            audioData.AddRange(data);
        }
    }

    // Whenever the Unity audio thread needs data, it calls this function for us to fill the float[] data. 
    void OnAudioRead(float[] data)
    {
        lock (audioData)
        {
            int currentCopyLength = Mathf.Min(data.Length, audioData.Count);
            // take slice of buffer
            audioData.CopyTo(0, data, 0, currentCopyLength);
            audioData.RemoveRange(0, currentCopyLength);
            if (currentCopyLength < data.Length)
            {
                Array.Fill(data, 0f, currentCopyLength, data.Length - currentCopyLength);
            }
        }
    }

    void OnSampleRequestReceive(string sessionID, long[] sampleIndices)
    {
        for (int i = 0; i < sampleIndices.Length; i++)
        {
            _markerIndices.Enqueue(sampleIndices[i]);
        }
    }
    private void OnFinalPacketReceived(string sessionID)
    {
        print("final packet recieved");
        finishProcessingDialogue.Invoke();
/*        LingotionLogger.Info($"Synthesis complete for session: {sessionID}");
        if (string.IsNullOrEmpty(characterAsset.characterName))
        {
            return;
        }
        engine.TryUnloadCharacter(characterAsset.characterName, characterAsset.moduleType);*/
    }
    void OnDestroy()
    {
        engine.OnAudioReceived -= OnAudioPacketReceive;
        engine.OnSynthesisComplete -= OnFinalPacketReceived;
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = null; // Clear the clip to release resources
        }
    }
}