using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MiaEndingFade : MonoBehaviour
{
    public Image fadePanel;
    public float fadeTime = 2f;
    public float startDelay = 0.3f;

    void Awake()
    {
        if (fadePanel == null) return;

        fadePanel.gameObject.SetActive(true);
        fadePanel.color = Color.black;

        RectTransform rect = fadePanel.rectTransform;

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    IEnumerator Start()
    {
        if (fadePanel == null) yield break;

        yield return new WaitForSecondsRealtime(startDelay);

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, fadeTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            fadePanel.color = new Color(
                0f, 0f, 0f,
                1f - Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        fadePanel.color = Color.clear;
        fadePanel.gameObject.SetActive(false);
    }
}