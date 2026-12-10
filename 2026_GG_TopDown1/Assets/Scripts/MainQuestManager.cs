
using UnityEngine;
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

    private Coroutine completeCoroutine;

    void Start()
    {
        if (questStarted)
            UpdateQuestUI();
        else if (questPanel != null)
            questPanel.SetActive(false);

        if (completeText != null)
            completeText.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (questStarted && questPanel != null)
            questPanel.SetActive(true);
    }

    public void StartQuest()
    {
        if (questStarted)
            return;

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
        {
            questStage = 3;
            UpdateQuestUI();
            ShowCompleteMessage();
        }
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
            _ => ""
        };

        questDescriptionText.richText = true;
        questDescriptionText.text =
            "<color=#FFD166>○ " + description + "</color>";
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
