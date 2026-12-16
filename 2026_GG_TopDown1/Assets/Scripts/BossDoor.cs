using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class BossDoor : MonoBehaviour
{
    [Header("대화 설정")]
    public DialogueBox dialogueBox;
    public GameObject prompt;
    public DialogueLine[] lockedLines;
    public DialogueLine[] openLines;

    [Header("적 습격")]
    public EnemySpawner enemySpawner;

    [Header("씬 이동")]
    public string nextScene = "PlayScene_Stage4";
    public int requiredKeys = 2;

    public bool checkedDoor;

    private bool nearby;
    private bool interacting;
    private bool loading;

    private TMP_Text promptText;

    void Start()
    {
        if (prompt != null)
        {
            promptText =
                prompt.GetComponentInChildren<TMP_Text>(true);

            prompt.SetActive(false);
        }
    }

    void Update()
    {
        if (dialogueBox == null)
            return;

        RefreshPrompt();

        if (!nearby || interacting || loading ||
            dialogueBox.isOpen || Time.timeScale <= 0f)
            return;

        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        interacting = true;

        if (!checkedDoor)
        {
            StartCoroutine(FirstInvestigation());
        }
        else if (GameData.keys >= requiredKeys)
        {
            StartCoroutine(OpenDoor());
        }
        else
        {
            StartCoroutine(NeedKeys());
        }
    }

    IEnumerator FirstInvestigation()
    {
        HidePrompt();

        yield return null;

        if (lockedLines != null && lockedLines.Length > 0)
        {
            dialogueBox.Show(lockedLines);

            yield return new WaitUntil(
                () => !dialogueBox.isOpen);
        }

        checkedDoor = true;

        if (enemySpawner != null)
            enemySpawner.SpawnEnemies();

        yield return new WaitUntil(
            () => Time.timeScale > 0f);

        interacting = false;
    }

    IEnumerator NeedKeys()
    {
        HidePrompt();

        yield return null;

        DialogueLine[] lines = new DialogueLine[]
        {
            new DialogueLine
            {
                speaker = "카이",
                text = "아직 열쇠가 부족해. 두 개의 열쇠가 필요해."
            }
        };

        dialogueBox.Show(lines);

        yield return new WaitUntil(
            () => !dialogueBox.isOpen);

        interacting = false;
    }

    IEnumerator OpenDoor()
    {
        HidePrompt();

        yield return null;

        if (openLines != null && openLines.Length > 0)
        {
            dialogueBox.Show(openLines);

            yield return new WaitUntil(
                () => !dialogueBox.isOpen);
        }

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogError("씬 등록 필요: " + nextScene);

            interacting = false;
            yield break;
        }

        loading = true;

        WeaponSystem weapon =
            FindFirstObjectByType<WeaponSystem>();

        if (weapon != null)
        {
            GameData.hasPipe = weapon.hasPipe;
            GameData.hasPistol = weapon.hasPistol;
            GameData.equippedWeapon = weapon.equippedWeapon;
        }

        GameData.hasSavedData = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextScene);
    }

    void RefreshPrompt()
    {
        if (prompt == null)
            return;

        bool show = nearby &&
                    !interacting &&
                    !loading &&
                    !dialogueBox.isOpen &&
                    Time.timeScale > 0f;

        prompt.SetActive(show);

        if (show && promptText != null)
        {
            if (checkedDoor &&
                GameData.keys >= requiredKeys)
            {
                promptText.text = "E : 문 열기";
            }
            else
            {
                promptText.text = "E : 조사하기";
            }
        }
    }

    void HidePrompt()
    {
        if (prompt != null)
            prompt.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        nearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        nearby = false;

        HidePrompt();
    }
}