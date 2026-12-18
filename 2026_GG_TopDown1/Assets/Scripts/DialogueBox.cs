using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    [Header("대화창 UI")]
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    [Header("캐릭터별 일러스트 UI")]
    public Image rowenPortraitImage;
    public Image kaiPortraitImage;
    public Image sentinelPortraitImage;

    [Header("선택지 UI")]
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    [Header("대화 상태")]
    public bool isOpen;
    public Talk nearTalk;
    public Door nearDoor;

    [Header("음악 상자 획득")]
    public Talk musicBoxRewardTalk;
    public ItemPickupUI itemPickupUI;

    [Header("메인 퀘스트")]
    public MainQuestManager questManager;
    public Talk questStartTalk;

    [Header("연출 상태")]
    public bool interactionLocked;

    [Header("미아 엔딩")]
    public Talk endingTalk;
    public MiaEndingController endingController;

    private Talk current;
    private DialogueLine[] lines;
    private int index;
    private bool choosing;
    private Action dialogueCompleted;

    private Sprite rowenDefaultSprite;
    private Sprite kaiDefaultSprite;
    private Sprite sentinelDefaultSprite;

    void Awake()
    {
        if (rowenPortraitImage != null)
            rowenDefaultSprite = rowenPortraitImage.sprite;

        if (kaiPortraitImage != null)
            kaiDefaultSprite = kaiPortraitImage.sprite;

        if (sentinelPortraitImage != null)
            sentinelDefaultSprite = sentinelPortraitImage.sprite;
    }

    void Start()
    {
        isOpen = choosing = false;

        SetActive(panel, false);
        SetActive(choicePanel, false);

        HideAllPortraits();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null)
            return;

        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame ||
                kb.numpad1Key.wasPressedThisFrame)
                Choose(1);

            else if (kb.digit2Key.wasPressedThisFrame ||
                     kb.numpad2Key.wasPressedThisFrame)
                Choose(2);

            return;
        }

        if (!kb.eKey.wasPressedThisFrame)
            return;

        if (isOpen)
            Next();

        else if (!interactionLocked)
        {
            if (nearTalk != null)
                Open(nearTalk);

            else if (nearDoor != null)
                nearDoor.Use();
        }
    }

    // NPC 대화 시작
    public void Open(Talk talk)
    {
        if (interactionLocked || talk == null)
            return;

        if (talk.lines == null || talk.lines.Length == 0)
        {
            Debug.LogWarning("대화 내용이 없습니다.");
            return;
        }

        BeginDialogue(talk.lines, talk, null);
    }

    // 연출용 대화
    public void Show(DialogueLine[] newLines)
    {
        Show(newLines, null);
    }

    public void Show(DialogueLine[] newLines, Action onCompleted)
    {
        if (newLines == null || newLines.Length == 0)
        {
            onCompleted?.Invoke();
            return;
        }

        BeginDialogue(newLines, null, onCompleted);
    }

    void BeginDialogue(
        DialogueLine[] newLines,
        Talk talk,
        Action onCompleted)
    {
        current = talk;
        lines = newLines;
        dialogueCompleted = onCompleted;

        index = 0;
        choosing = false;
        isOpen = true;

        SetActive(panel, true);
        SetActive(choicePanel, false);

        ShowLine();
    }

    // 현재 대사 표시
    void ShowLine()
    {
        if (lines == null || index >= lines.Length)
            return;

        DialogueLine line = lines[index];

        if (nameText != null)
            nameText.text = line.speaker;

        if (bodyText != null)
            bodyText.text = line.text;

        UpdatePortrait(line);

        // 미아 엔딩 대화에서는 선택지 표시 금지
        if (index == lines.Length - 1 &&
            current != null &&
            current != endingTalk &&
            !string.IsNullOrWhiteSpace(current.choice1))
        {
            ShowChoices();
        }
    }

    // 캐릭터 일러스트
    void UpdatePortrait(DialogueLine line)
    {
        HideAllPortraits();

        Image portrait = null;
        Sprite defaultSprite = null;

        switch (line.speaker?.Trim())
        {
            case "로웬":
            case "미아":
                portrait = rowenPortraitImage;
                defaultSprite = rowenDefaultSprite;
                break;

            case "카이":
                portrait = kaiPortraitImage;
                defaultSprite = kaiDefaultSprite;
                break;

            case "센티널-07":
                portrait = sentinelPortraitImage;
                defaultSprite = sentinelDefaultSprite;
                break;
        }

        if (portrait == null)
            return;

        portrait.sprite = line.portrait != null
            ? line.portrait
            : defaultSprite;

        portrait.gameObject.SetActive(portrait.sprite != null);
    }

    void HideAllPortraits()
    {
        if (rowenPortraitImage != null)
            rowenPortraitImage.gameObject.SetActive(false);

        if (kaiPortraitImage != null)
            kaiPortraitImage.gameObject.SetActive(false);

        if (sentinelPortraitImage != null)
            sentinelPortraitImage.gameObject.SetActive(false);
    }

    // 다음 대사
    void Next()
    {
        if (choosing)
            return;

        index++;

        if (lines != null && index < lines.Length)
        {
            ShowLine();
            return;
        }

        Talk finishedTalk = current;

        Close();

        // 미아 마지막 대화 종료
        if (finishedTalk != null && finishedTalk == endingTalk)
        {
            if (questManager != null)
                questManager.CompleteFinalQuest();

            if (endingController != null)
            {
                interactionLocked = true;
                endingController.PlayEnding();
            }
            else
            {
                Debug.LogWarning("Ending Controller 연결 필요");
            }

            return;
        }

        ProcessDialogueRewards(finishedTalk);
    }

    // 대화 보상 및 퀘스트 시작
    void ProcessDialogueRewards(Talk finishedTalk)
    {
        if (finishedTalk == null)
            return;

        if (finishedTalk == musicBoxRewardTalk &&
            itemPickupUI != null)
        {
            itemPickupUI.GetMusicBox();
        }

        if (finishedTalk == questStartTalk &&
            questManager != null)
        {
            questManager.StartQuest();
        }
    }

    // 선택지 표시
    void ShowChoices()
    {
        if (current == null || choicePanel == null)
            return;

        choosing = true;

        if (choiceText1 != null)
            choiceText1.text = "1. " + current.choice1;

        if (choiceText2 != null)
            choiceText2.text = "2. " + current.choice2;

        SetActive(choicePanel, true);
    }

    // 선택지 실행
    public void Choose(int number)
    {
        if (!choosing || current == null ||
            (number != 1 && number != 2))
            return;

        Talk selectedTalk = current;

        Close();

        if (number == 1)
            selectedTalk.onChoice1?.Invoke();
        else
            selectedTalk.onChoice2?.Invoke();

        if (!isOpen)
            ProcessDialogueRewards(selectedTalk);
    }

    // 대화 종료
    void Close()
    {
        Action completed = dialogueCompleted;
        dialogueCompleted = null;

        choosing = isOpen = false;
        current = null;
        lines = null;
        index = 0;

        HideAllPortraits();

        SetActive(choicePanel, false);
        SetActive(panel, false);

        Debug.Log("[DialogueBox] 대화 종료");

        completed?.Invoke();
    }

    void SetActive(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }
}