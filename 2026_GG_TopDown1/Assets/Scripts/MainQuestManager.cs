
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
    public bool questStarted = false;
    public bool questCompleted = false;
    public int questStage = 0;

    private Coroutine completeCoroutine;

    void Start()
    {
        if (questStarted)
        {
            UpdateQuestUI();
        }
        else if (questPanel != null)
        {
            questPanel.SetActive(false);
        }

        if (completeText != null)
            completeText.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (questStarted && questPanel != null)
        {
            if (!questPanel.activeSelf)
                questPanel.SetActive(true);
        }
    }

    // 1단계: 메인 퀘스트 시작
    public void StartQuest()
    {
        if (questStarted)
            return;

        questStarted = true;
        questCompleted = false;
        questStage = 1;

        UpdateQuestUI();

        Debug.Log("메인 퀘스트 시작!");
    }

    // 2단계: 작업대 접근
    public void ReachWeaponTable()
    {
        if (!questStarted || questStage != 1)
            return;

        questStage = 2;

        UpdateQuestUI();
        ShowCompleteMessage();

        Debug.Log("작업대 도착 완료!");
    }

    // 3단계: 무기 획득
    public void CollectWeapons()
    {
        if (!questStarted || questStage >= 3)
            return;

        questStage = 3;

        UpdateQuestUI();
        ShowCompleteMessage();

        Debug.Log("무기 획득 완료!");
    }

    // 4단계: 도시 탐색 시작
    public void ExploreCity()
    {
        if (!questStarted || questStage != 3)
            return;

        questStage = 4;

        UpdateQuestUI();
        ShowCompleteMessage();

        Debug.Log("도시 탐색 퀘스트 시작!");
    }

    // 현재 퀘스트만 표시
    void UpdateQuestUI()
    {
        if (questPanel != null)
            questPanel.SetActive(true);

        if (questTitleText != null)
            questTitleText.text = "MAIN QUEST";

        if (questDescriptionText == null)
            return;

        questDescriptionText.richText = true;

        switch (questStage)
        {
            case 1:
                questDescriptionText.text =
                    "<color=#FFD166>○ 작업대로 이동하기</color>";
                break;

            case 2:
                questDescriptionText.text =
                    "<color=#FFD166>○ 장비 챙기기</color>";
                break;

            case 3:
                questDescriptionText.text =
                    "<color=#FFD166>○ 문 밖으로 나가기</color>";
                break;

            case 4:
                questDescriptionText.text =
                    "<color=#FFD166>○ 도시를 탐색하기</color>";
                break;

            default:
                questDescriptionText.text = "";
                break;
        }
    }

    // 퀘스트 완료 알림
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

        if (completeText != null)
            completeText.gameObject.SetActive(false);

        completeCoroutine = null;
    }
}
