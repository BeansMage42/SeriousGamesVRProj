using UnityEngine;

public class THEFUTUREISNOW : MonoBehaviour
{

    [SerializeField] private TextAsset testDialogue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // print("fart sound");

        DialogueManager.Instance.EnterDialogueMode(testDialogue, "butts");
    }

    // Update is called once per frame
    void Update()
    {
        //print("the future is now");
    }
}
