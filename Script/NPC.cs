using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
 
public class NPC : MonoBehaviour 
{ 
    public Dialogue dialogue; 
    public GameObject dialogueUI; // Reference to the dialogue UI 
    private bool isDialogueActive = false; 
 
    private void OnTriggerEnter2D(Collider2D collision) 
    { 
        if (collision.gameObject.CompareTag("Player") && !isDialogueActive) 
        { 
            StartDialogue(); 
            if (dialogueUI != null) 
            { 
                dialogueUI.SetActive(true); // Show the dialogue UI 
            } 
        } 
    } 
 
    private void OnTriggerExit2D(Collider2D collision) 
    { 
        if (collision.gameObject.CompareTag("Player")) 
        { 
            isDialogueActive = false; 
            FindObjectOfType<DialogueManager>().EndDialogue(); 
            if (dialogueUI != null) 
            { 
                dialogueUI.SetActive(false); // Hide the dialogue UI 
            } 
        } 
    } 
 
    private void StartDialogue() 
    { 
        isDialogueActive = true; 
        FindObjectOfType<DialogueManager>().StartDialogue(dialogue); 
    } 
}