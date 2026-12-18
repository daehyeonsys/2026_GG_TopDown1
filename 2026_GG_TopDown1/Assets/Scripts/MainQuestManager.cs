using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class MainQuestManager : MonoBehaviour
{
    [Header("메인 퀘스트 UI")]
    public GameObject questPanel;
    public TMP_Text questTitleText;
    public TMP_Text questDescriptionText;

    [Header("퀘스트 완료 메시지")]
    public TMP_Text completeText;
    public float completeDisplayTime = 2f;

    [Header("퀘스트 상태")]
    public bool questStarted;
    public bool questCompleted;
    public int questStage;

    [Header("최종 스테이지")]
    public Damageable bossHealth;
    public CentralControlFacility controlFacility;

    private Coroutine completeCoroutine;
    private bool isBossStage;
    private bool isMiaStage;

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        isBossStage = sceneName == "PlayScene_Stage4";
        isMiaStage = sceneName == "PlayScene_MiaEnding";

        if (completeText != null)
            completeText.gameObject.SetActive(false);

        // 보스 스테이지 진입
        if (isBossStage)
        {
            questStarted = true;
            questCompleted = false;
            questStage = 7;
        }

        // 미아 씬 진입
        if (isMiaStage)
        {
            questStarted = true;
            questCompleted = false;
            questStage = 10;
        }

        if (questStarted)
            UpdateQuestUI();
        else if (questPanel != null)
            questPanel.SetActive(false);
    }

    void LateUpdate()
    {
        if (questStarted && questPanel != null)
            questPanel.SetActive(true);

        if (!isBossStage) return;

        // 중앙 제어 시스템 종료 확인
        if (controlFacility != null &&
            controlFacility.systemShutdown)
        {
            if (questStage < 9)
                ChangeStage(questStage, 9);
        }
        // 보스 처치 확인
        else if (bossHealth != null &&
                 bossHealth.IsDead)
        {
            if (questStage == 7)
                ChangeStage(7, 8);
        }
    }

    public void StartQuest()
    {
        if (questStarted) return;

        questStarted = true;
        questCompleted = false;
        questStage = 1;

        UpdateQuestUI();
    }

    public void ReachWeaponTable()
    {
        ChangeStage(1, 2);
    }

    public void CollectWeapons()
    {
        if (questStarted && questStage < 3)
            ChangeStage(questStage, 3);
    }

    public void ExploreCity()
    {
        ChangeStage(3, 4);
    }

    public void GoToCommunication()
    {
        ChangeStage(4, 5);
    }

    public void GoToControlCenter()
    {
        if (questStage == 4 || questStage == 5)
            ChangeStage(questStage, 6);
    }

    // 최종 퀘스트 완료
    public void CompleteFinalQuest()
    {
        if (!isMiaStage || questStage != 10)
            return;

        questCompleted = true;
        ChangeStage(10, 11);
    }

    void ChangeStage(int current, int next)
    {
        if (!questStarted || questStage != current)
            return;

        questStage = next;

        UpdateQuestUI();
        ShowCompleteMessage();
    }

    void UpdateQuestUI()
    {
        if (questPanel != null)
            questPanel.SetActive(true);

        if (questTitleText != null)
            questTitleText.text = "MAIN QUEST";

        if (questDescriptionText == null)
            return;

        string description = questStage switch
        {
            1 => "작업대로 이동하기",
            2 => "장비 챙기기",
            3 => "문 밖으로 나가기",
            4 => "도시를 탐색하기",
            5 => "통신소로 이동하기",
            6 => "중앙 제어 시설로 이동하기",
            7 => "센티넬-07 처치하기",
            8 => "중앙 제어 시설 조작하기",
            9 => "미아에게 돌아가기",
            10 => "미아에게 마지막 메시지 전달하기",
            11 => "모든 퀘스트 완료",
            _ => ""
        };

        questDescriptionText.richText = true;

        questDescriptionText.text =
            questCompleted
            ? "<color=#FFD166>✓ " + description + "</color>"
            : "<color=#FFD166>○ " + description + "</color>";
    }

    void ShowCompleteMessage()
    {
        if (completeText == null)
            return;

        completeText.text = "퀘스트 완료!";
        completeText.gameObject.SetActive(true);

        if (completeCoroutine != null)
            StopCoroutine(completeCoroutine);

        completeCoroutine =
            StartCoroutine(HideCompleteMessage());
    }

    IEnumerator HideCompleteMessage()
    {
        yield return new WaitForSecondsRealtime(
            completeDisplayTime
        );

        completeText.gameObject.SetActive(false);
        completeCoroutine = null;
    }
}