using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class BossDoor : MonoBehaviour
{
    public DialogueBox dialogueBox;
    public GameObject prompt;
    public DialogueLine[] lockedLines;

    public EnemySpawner enemySpawner;

    private bool nearby;
    private bool interacting;

    public bool checkedDoor;

    void Start()
    {
        if (prompt != null)
            prompt.SetActive(false);
    }

    void Update()
    {
        if (!nearby ||
            interacting ||
            checkedDoor ||
            dialogueBox == null ||
            dialogueBox.isOpen)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            interacting = true;
            StartCoroutine(OpenDialogue());
        }
    }

    IEnumerator OpenDialogue()
    {
        if (prompt != null)
            prompt.SetActive(false);

        yield return null;

        dialogueBox.Show(lockedLines);

        // 카이의 독백이 끝날 때까지 대기
        yield return new WaitUntil(
            () => !dialogueBox.isOpen);

        checkedDoor = true;

        // 독백 종료 후 적 생성
        if (enemySpawner != null)
            enemySpawner.SpawnEnemies();

        interacting = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        nearby = true;

        if (prompt != null &&
            !checkedDoor &&
            !interacting)
        {
            prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        nearby = false;

        if (prompt != null)
            prompt.SetActive(false);
    }
}