using UnityEngine;

public class AutoDialogueTrigger : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public DialogueLine[] lines;
    public bool playOnce = true;

    private bool hasPlayed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playOnce && hasPlayed)
            return;

        if (dialogueBox == null || dialogueBox.isOpen)
            return;

        if (lines == null || lines.Length == 0)
            return;

        hasPlayed = true;
        dialogueBox.Show(lines);
    }
}