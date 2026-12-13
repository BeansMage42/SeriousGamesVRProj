using UnityEngine;
using UnityEngine;
using UnityEngine.InputSystem;
public class THEFUTUREISNOW : MonoBehaviour
{

    [SerializeField] private TextAsset testDialogue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // print("fart sound");

       // DialogueManager.Instance.EnterDialogueMode(testDialogue, "butts");
    }

    // Update is called once per frame
    void Update()
    {
        //print("the future is now");

        if (Keyboard.current.numpad1Key.wasPressedThisFrame)
        {
            print("keypressed");
            DialogueManager.Instance.EnterDialogueMode(testDialogue, "butts");
        }
    }

    public void OnActivate()
    {
        DialogueManager.Instance.EnterDialogueMode(testDialogue, "butts");
    }
}
