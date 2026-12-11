using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.UI; 
 
public class DialogueManager : MonoBehaviour 
{ 
    public Text dialogueText; 
    private Queue<string> sentences; 
    public bool isDialogueActive = false; // Flag to track if a dialogue is active 
 
    void Start() 
    { 
        sentences = new Queue<string>(); 
    } 
 
    void Update() 
    { 
        if (isDialogueActive && Input.GetKeyDown(KeyCode.E)) 
        { 
            DisplayNextSentence(); 
        } 
    } 
 
    public void StartDialogue(Dialogue dialogue) 
    { 
        sentences.Clear(); 
 
        foreach (string sentence in dialogue.sentences) 
        { 
            sentences.Enqueue(sentence); 
        } 
 
        isDialogueActive = true; // Dialogue starts 
        DisplayNextSentence(); 
    } 
 
    public void DisplayNextSentence() 
    { 
        if (sentences.Count == 0) 
        { 
            EndDialogue(); 
            return; 
        } 
 
        string sentence = sentences.Dequeue(); 
        dialogueText.text = sentence; 
    } 
 
    public void EndDialogue() 
    { 
        isDialogueActive = false; // Dialogue ends 
        Debug.Log("End of conversation."); 
        // Optionally, clear the dialogue text or reset other states 
    } 
 
    // This method is called when the button is clicked. 
    public void OnButtonClick() 
    { 
        if (isDialogueActive) 
        { 
            DisplayNextSentence(); 
        } 
    } 
}