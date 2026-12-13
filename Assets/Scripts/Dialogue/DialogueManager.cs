using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Ink.Runtime;
using Unity.VisualScripting;
using System;
using Lingotion.Thespeon.Core;
using Lingotion.Thespeon.Engine;
using Lingotion.Thespeon.Inputs;
using UnityEngine.InputSystem;



#if UNITY_EDITOR
using Unity.Burst;
#endif

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    [Header("Dialogue UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI namePlate;
    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;

    [Header("Dialogue Speed")]
    [SerializeField] private float dialogueSpeed;
    private float currentTypeSpeed;
    private bool isTyping;
    private char[] letters;
    [SerializeField] private string font_name;

    private Story currentStory;

    public bool isPlaying { get; private set; }

    public SimpleCharacter simpleCharacter;
    private ThespeonComponent engine;
    private AudioSource audioSource;
    private List<float> audioData;
    private AudioClip audioClip;


    //[SerializeField] private PlayerController player;

    //public DialogueVariables variables { get; private set; }

    //[Header("Load Globals JSON")]
    //[SerializeField] private TextAsset loadGlobalsJSON;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        init();
       // variables = new DialogueVariables(loadGlobalsJSON);
    }

    // Start is called before the first frame update
    void init()
    {
        panel.SetActive(false);
        isPlaying = false;
        currentTypeSpeed = dialogueSpeed;

        choicesText = new TextMeshProUGUI[choices.Length];
        int index = 0;
        foreach (var choice in choices)
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }
        simpleCharacter.finishProcessingDialogue += BeginTyping;
/*#if UNITY_EDITOR
        if (BurstCompiler.Options.EnableBurstDebug)
        {
            Debug.LogWarning("[Warning] Burst Native Debug Mode Compilation is ON; performance will be slower in Editor when running Thespeon on CPU.");
        }
#endif

        engine = GetComponent<ThespeonComponent>();
        // Connect callback when audio is received from Thespeon
        engine.OnAudioReceived += OnAudioPacketReceive;
        // Initialize audio data buffer
        audioData = new();
        // Create a streaming audio clip for playback
        audioClip = AudioClip.Create("ThespeonClip", 1024, 1, 44100, true, OnAudioRead);
        // Start streaming audio from the clip
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClip;*/
    }
    private void Update()
    {
       /* if (Keyboard.current.numpad1Key.wasPressedThisFrame)
        {
            print("keypressed");
            MakeChoice(0);
        }*/
        if (!isPlaying)
        {
            return;
        }
        
        
    }

    public void ContinueDialogueInput()
    {
        ContinueStory();
    }

    public void EnterDialogueMode(TextAsset newStory, string name)
    {
        print("engage");
        namePlate.text = name;
        currentStory = new Story(newStory.text);
        panel.SetActive(true);
        isPlaying = true;
       // player.ChangeGamePlayState(isPlaying);

       // variables.StartLisening(currentStory);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ContinueStory();

    }
    public void EnterDialogueMode(Story newStory, string name)
    {
        Debug.Log("specialEnterDialogue");
        namePlate.text = name;
        currentStory = newStory;
        panel.SetActive(true);
        isPlaying = true;
        //player.ChangeGamePlayState(isPlaying);

        //variables.StartLisening(currentStory);

        ContinueStory();

    }

    public void ExitDialogueMode()
    {
        Debug.Log("exit");
        //variables.StopListening(currentStory);
        isPlaying = false;
        //player.ChangeGamePlayState(isPlaying);
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;

    }

    private void ContinueStory()
    {
        if (currentStory != null && currentStory.canContinue && currentStory.currentChoices.Count == 0)
        {
            if (!isTyping)
            {
                currentTypeSpeed = dialogueSpeed;
                string temp = currentStory.Continue();
                letters = temp.ToCharArray();
                //print(letters);
                // CreateAudio(temp);
                simpleCharacter.createnewdialogue(letters);
                //StartCoroutine(TypeDialogue(letters));
            }


            // dialogueText.text = currentStory.Continue();
            // GetCurrentChoices();
        }
        else if (!isTyping)
        {
            // Debug.Log("exiting");
            ExitDialogueMode();
        }
        else
        {
            currentTypeSpeed = 0;
          //  simpleCharacter
            Debug.Log("skip");
        }
    }

    private void GetCurrentChoices()
    {
        List<Choice> currentChoices = currentStory.currentChoices;
        int index = 0;
        foreach (Choice choice in currentChoices)
        {
            choices[index].gameObject.SetActive(true);
            choicesText[index].text = choice.text;
            index++;
        }
        for (int i = index; i < choices.Length; i++)
        {
            choices[i].gameObject.SetActive(false);
        }
        if (choices.Length <= 0)
        {
            Debug.Log("unlock");
            ContinueStory();
        }
    }
    

    public void MakeChoice(int choiceIndex)
    {
        Debug.Log("you chose" + choiceIndex);
        currentStory.ChooseChoiceIndex(choiceIndex);
        ContinueStory();
    }
    private void BeginTyping()
    {
        StartCoroutine(TypeDialogue(letters));
    }
    private IEnumerator TypeDialogue(char[] toType)
    {
        dialogueText.text = "";
        isTyping = true;
        SetChoiceVisibility(false);
        bool is_blurry = false;
        //string string2 = "before \"inside\" after";
        for (int i = 0; i < toType.Length; i++)
        {
            if (toType[i].Equals('^'))
            {
                is_blurry = !is_blurry;
                if (is_blurry)
                {
                    dialogueText.text += $"<font=\"{font_name}\"><allcaps><alpha=#22>";
                }
                else
                {
                    dialogueText.text += "</font></allcaps><alpha=#FF>";
                }
                continue;
            }
            dialogueText.text += toType[i];
            yield return new WaitForSeconds(currentTypeSpeed);
        }

        isTyping = false;

        GetCurrentChoices();
    }
    private void SetChoiceVisibility(bool state)
    {
        foreach (GameObject button in choices)
        {
            button.SetActive(state);
        }
    }

    private void CreateAudio(string text)
    {
        print("begin mking audio" + text);
        ThespeonInput input = new(new List<ThespeonInputSegment>() { new(text) });
        engine.Synthesize(input, sessionID: "SampleSynthesisSession");
        audioSource.Play();
        print("end making audio");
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

}
