
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectInteraction : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public GameObject prompt;
    public DialogueLine[] lines;
    public bool repeatable = true;

    private bool isNear;
    private bool investigated;
    private bool wasOpen;

    void Start()
    {
        prompt.SetActive(false);
    }

    void LateUpdate()
    {
        bool canInteract = isNear && !dialogueBox.isOpen
            && (repeatable || !investigated);

        prompt.SetActive(canInteract);

        if (canInteract && !wasOpen &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (lines == null || lines.Length == 0)
                return;

            dialogueBox.Show(lines);
            investigated = true;
            prompt.SetActive(false);
        }

        wasOpen = dialogueBox.isOpen;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isNear = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isNear = false;
    }
}
