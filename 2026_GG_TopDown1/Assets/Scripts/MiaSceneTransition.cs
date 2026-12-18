using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MiaSceneTransition : MonoBehaviour
{
    [Header("대화 시스템")]
    public DialogueBox dialogueBox;

    [Header("씬 이동")]
    public string sceneName = "PlayScene_MiaEnding";

    [Header("페이드 설정")]
    public Image fadePanel;
    public float fadeTime = 2f;

    private bool transitioning;

    void Awake()
    {
        if (fadePanel == null) return;

        fadePanel.color = Color.clear;
        fadePanel.gameObject.SetActive(false);
    }

    public void BeginTransition()
    {
        if (transitioning) return;

        if (dialogueBox == null || fadePanel == null)
        {
            Debug.LogError("씬 전환 Inspector 연결 확인");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("씬 등록 및 이름 확인: " + sceneName);
            return;
        }

        transitioning = true;
        StartCoroutine(Transition());
    }

    IEnumerator Transition()
    {
        // 대화 종료 대기
        yield return null;

        while (dialogueBox.isOpen)
            yield return null;

        dialogueBox.interactionLocked = true;
        Time.timeScale = 0f;

        // 페이드 시작
        fadePanel.gameObject.SetActive(true);
        fadePanel.color = Color.clear;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, fadeTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadePanel.color = new Color(
                0f, 0f, 0f,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        fadePanel.color = Color.black;

        yield return new WaitForSecondsRealtime(0.3f);

        // 미아 엔딩 씬 이동
        Time.timeScale = 1f;

        Debug.Log("미아 씬 이동: " + sceneName);

        SceneManager.LoadScene(sceneName);
    }
}