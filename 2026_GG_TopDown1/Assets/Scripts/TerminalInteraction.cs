
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TerminalInteraction : MonoBehaviour
{
    [Header("단말기 UI")]
    public GameObject terminalPanel;
    public GameObject terminalPrompt;
    public TerminalAnalysis terminalAnalysis;

    [Header("화면 전환")]
    public CanvasGroup fadePanel;
    public float fadeTime = 0.5f;

    [Header("플레이어")]
    public TopDownPlayerFixed playerMovement;
    public Rigidbody2D playerRb;
    public DialogueBox dialogueBox;

    [Header("단말기 효과음")]
    public AudioSource audioSource;
    public AudioClip bootSound;

    [Header("스토리 진행")]
    public MainQuestManager questManager;
    public DialogueLine[] endingLines;
    public bool storyCompleted;

    private bool playerNearby;
    private bool terminalOpen;
    private bool transitioning;
    private bool movementWasEnabled;

    void Start()
    {
        terminalPanel.SetActive(false);
        terminalPrompt.SetActive(false);

        fadePanel.gameObject.SetActive(true);
        fadePanel.alpha = 0f;
        fadePanel.blocksRaycasts = false;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null || transitioning)
            return;

        if (terminalOpen)
        {
            if (kb.escapeKey.wasPressedThisFrame ||
                (terminalAnalysis.isFinished &&
                 kb.eKey.wasPressedThisFrame))
            {
                StartCoroutine(CloseTerminal());
            }

            return;
        }

        if (dialogueBox.isOpen)
            return;

        if (playerNearby && kb.eKey.wasPressedThisFrame)
            StartCoroutine(OpenTerminal());
    }

    IEnumerator OpenTerminal()
    {
        transitioning = true;
        terminalPrompt.SetActive(false);

        movementWasEnabled = playerMovement.enabled;
        playerMovement.enabled = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        fadePanel.transform.SetAsLastSibling();

        yield return Fade(0f, 1f);

        terminalPanel.SetActive(true);
        terminalOpen = true;

        if (audioSource != null && bootSound != null)
            audioSource.PlayOneShot(bootSound);

        yield return Fade(1f, 0f);

        transitioning = false;
    }

    IEnumerator CloseTerminal()
    {
        transitioning = true;

        bool finished = terminalAnalysis.isFinished;

        yield return Fade(0f, 1f);

        terminalPanel.SetActive(false);
        terminalOpen = false;

        yield return Fade(1f, 0f);

        if (finished && !storyCompleted)
        {
            if (endingLines != null && endingLines.Length > 0)
            {
                dialogueBox.Show(endingLines);

                yield return new WaitUntil(
                    () => !dialogueBox.isOpen
                );

                questManager.GoToControlCenter();
                storyCompleted = true;
            }
        }

        playerMovement.enabled = movementWasEnabled;
        terminalPrompt.SetActive(playerNearby);

        transitioning = false;
    }

    IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        fadePanel.alpha = from;
        fadePanel.blocksRaycasts = true;

        while (elapsed < fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;

            fadePanel.alpha = Mathf.Lerp(
                from, to, elapsed / fadeTime
            );

            yield return null;
        }

        fadePanel.alpha = to;
        fadePanel.blocksRaycasts = to > 0f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (!terminalOpen && !transitioning)
            terminalPrompt.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;
        terminalPrompt.SetActive(false);
    }
}
