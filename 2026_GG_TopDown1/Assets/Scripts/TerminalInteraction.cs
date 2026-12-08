
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TerminalInteraction : MonoBehaviour
{
    [Header("단말기 UI")]
    public GameObject terminalPanel;
    public GameObject terminalPrompt;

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

    private bool playerNearby = false;
    private bool terminalOpen = false;
    private bool transitioning = false;
    private bool movementWasEnabled;

    void Start()
    {
        if (terminalPanel != null)
            terminalPanel.SetActive(false);

        if (terminalPrompt != null)
            terminalPrompt.SetActive(false);

        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            fadePanel.alpha = 0f;
            fadePanel.blocksRaycasts = false;
        }
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null || transitioning)
            return;

        if (terminalOpen)
        {
            if (kb.escapeKey.wasPressedThisFrame)
                StartCoroutine(CloseTerminal());

            return;
        }

        if (dialogueBox != null && dialogueBox.isOpen)
            return;

        if (playerNearby && kb.eKey.wasPressedThisFrame)
        {
            StartCoroutine(OpenTerminal());
        }
    }

    IEnumerator OpenTerminal()
    {
        if (terminalPanel == null ||
            fadePanel == null ||
            playerMovement == null)
        {
            Debug.LogError("단말기 Inspector 연결을 확인하세요.");
            yield break;
        }

        transitioning = true;

        if (terminalPrompt != null)
            terminalPrompt.SetActive(false);

        // 플레이어 이동 정지
        movementWasEnabled = playerMovement.enabled;
        playerMovement.enabled = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        // 화면 어두워지기
        fadePanel.transform.SetAsLastSibling();

        yield return StartCoroutine(Fade(0f, 1f));

        // 단말기 UI 활성화
        terminalPanel.SetActive(true);
        terminalOpen = true;

        // 부팅 효과음 재생
        if (audioSource != null && bootSound != null)
        {
            audioSource.PlayOneShot(bootSound);
        }

        // 화면 밝아지기
        yield return StartCoroutine(Fade(1f, 0f));

        transitioning = false;
    }

    IEnumerator CloseTerminal()
    {
        transitioning = true;

        // 화면 어두워지기
        yield return StartCoroutine(Fade(0f, 1f));

        // 단말기 UI 닫기
        terminalPanel.SetActive(false);
        terminalOpen = false;

        // 기존 게임 화면 복귀
        yield return StartCoroutine(Fade(1f, 0f));

        // 플레이어 이동 재개
        if (playerMovement != null)
            playerMovement.enabled = movementWasEnabled;

        if (terminalPrompt != null)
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
                from,
                to,
                Mathf.Clamp01(elapsed / fadeTime)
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
        {
            if (terminalPrompt != null)
                terminalPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        if (terminalPrompt != null)
            terminalPrompt.SetActive(false);
    }
}
