using UnityEngine;

public class NPC : MonoBehaviour, IInteractable
{
    [Header("NPC Settings")]
    public string npcName = "Friendly Fisherman";
    public string[] dialogueLines = {
        "Hello there, young angler!",
        "The fish are biting well today.",
        "Try fishing near the old dock!"
    };
    
    private int currentDialogueIndex = 0;
    
    public void Interact(PlayerController2D player)
    {
        ShowDialogue();
    }
    
    private void ShowDialogue()
    {
        if (dialogueLines.Length > 0)
        {
            Debug.Log($"{npcName}: {dialogueLines[currentDialogueIndex]}");
            currentDialogueIndex = (currentDialogueIndex + 1) % dialogueLines.Length;
        }
    }
}
