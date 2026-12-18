using UnityEngine;
using System.Collections;

public class CentralControlFacility : MonoBehaviour
{
    [Header("보스 정보")]
    public Damageable bossHealth;

    [Header("대화 시스템")]
    public DialogueBox dialogueBox;
    public DialogueLine[] lockedLines;
    public DialogueLine[] shutdownLines;

    [Header("정지 대상 로봇")]
    public GameObject[] robotRoots;

    [Header("로봇 생성 시스템")]
    public MonoBehaviour[] robotSpawners;

    [Header("시스템 상태")]
    public bool systemShutdown;

    [Header("미아 씬 이동")]
    public MiaSceneTransition sceneTransition;

    public void ShutdownSystem()
    {
        if (systemShutdown) return;

        if (bossHealth == null || dialogueBox == null)
        {
            Debug.LogError("중앙 제어시설 연결 확인");
            return;
        }

        if (!bossHealth.IsDead)
        {
            StartCoroutine(ShowLockedDialogue());
            return;
        }

        if (sceneTransition == null)
            sceneTransition = GetComponent<MiaSceneTransition>();

        if (sceneTransition == null)
        {
            Debug.LogError("씬 전환 연결 확인");
            return;
        }

        systemShutdown = true;

        StopRobots();
        StartCoroutine(ShutdownSequence());
    }

    IEnumerator ShowLockedDialogue()
    {
        yield return null;

        if (lockedLines != null && lockedLines.Length > 0)
            dialogueBox.Show(lockedLines);
    }

    IEnumerator ShutdownSequence()
    {
        yield return null;

        if (shutdownLines != null && shutdownLines.Length > 0)
        {
            dialogueBox.Show(shutdownLines);

            yield return null;

            // 마지막 대화가 끝날 때까지 대기
            while (dialogueBox.isOpen)
                yield return null;
        }

        Debug.Log("[시스템] 종료 대화 완료");

        sceneTransition.BeginTransition();

        Debug.Log("[시스템] 미아 씬 전환 요청");
    }

    void StopRobots()
    {
        if (robotSpawners != null)
        {
            foreach (var spawner in robotSpawners)
            {
                if (spawner == null) continue;

                spawner.StopAllCoroutines();
                spawner.enabled = false;
            }
        }

        if (robotRoots != null)
        {
            foreach (var robot in robotRoots)
            {
                if (robot != null)
                    robot.SetActive(false);
            }
        }
    }
}