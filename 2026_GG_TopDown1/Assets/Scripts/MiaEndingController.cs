using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class MiaEndingController : MonoBehaviour
{
    [Header("폰트")]
    public TMP_FontAsset fontAsset;

    [Header("플레이어")]
    public GameObject player;

    [Header("엔딩 시간")]
    public float fadeTime = 2f;
    public float endingTime = 7f;

    [Header("메인 메뉴")]
    public bool returnToMenu = true;
    public string menuScene = "MainMenu";

    private Image background;
    private CanvasGroup titleGroup;
    private bool endingStarted;

    public void PlayEnding()
    {
        if (endingStarted) return;

        if (fontAsset == null)
        {
            Debug.LogError("엔딩 폰트 연결 필요");
            return;
        }

        endingStarted = true;

        CreateEndingUI();
        StartCoroutine(EndingSequence());
    }

    void StopPlayer()
    {
        if (player == null) return;

        var movement =
            player.GetComponentInChildren<TopDownPlayerFixed>(true);

        var combat =
            player.GetComponentInChildren<PlayerCombat>(true);

        var rb =
            player.GetComponent<Rigidbody2D>();

        if (movement != null)
            movement.enabled = false;

        if (combat != null)
            combat.enabled = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    void CreateEndingUI()
    {
        GameObject obj = new GameObject(
            "EndingCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler)
        );

        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 2000;

        CanvasScaler scaler =
            obj.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        GameObject bg = new GameObject(
            "Background",
            typeof(RectTransform),
            typeof(Image)
        );

        bg.transform.SetParent(obj.transform, false);

        background = bg.GetComponent<Image>();
        background.color = Color.clear;

        Stretch(background.rectTransform);

        GameObject title = new GameObject(
            "TitleGroup",
            typeof(RectTransform),
            typeof(CanvasGroup)
        );

        title.transform.SetParent(obj.transform, false);

        Stretch(title.GetComponent<RectTransform>());

        titleGroup = title.GetComponent<CanvasGroup>();
        titleGroup.alpha = 0f;

        CreateText(
            title.transform,
            "마지막 배달",
            80,
            40,
            new Color32(232, 203, 163, 255),
            FontStyles.Bold
        );

        CreateText(
            title.transform,
            "THE LAST DELIVERY",
            32,
            -45,
            new Color32(181, 161, 135, 255),
            FontStyles.Normal
        );
    }

    void CreateText(
        Transform parent,
        string content,
        float size,
        float y,
        Color color,
        FontStyles style)
    {
        GameObject obj = new GameObject(
            content,
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(parent, false);

        var text = obj.GetComponent<TextMeshProUGUI>();

        text.text = content;
        text.font = fontAsset;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        RectTransform rect = text.rectTransform;

        rect.anchorMin = rect.anchorMax =
            new Vector2(0.5f, 0.5f);

        rect.sizeDelta = new Vector2(1600, 130);
        rect.anchoredPosition = new Vector2(0, y);
    }

    void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    IEnumerator EndingSequence()
    {
        StopPlayer();

        Time.timeScale = 0f;

        yield return Fade(0f, 1f, false);

        yield return new WaitForSecondsRealtime(0.5f);

        yield return Fade(0f, 1f, true);

        yield return new WaitForSecondsRealtime(endingTime);

        if (!returnToMenu) yield break;

        if (!Application.CanStreamedLevelBeLoaded(menuScene))
        {
            Debug.LogError("메인 메뉴 씬 등록 확인");
            yield break;
        }

        yield return Fade(1f, 0f, true);

        Time.timeScale = 1f;

        SceneManager.LoadScene(menuScene);
    }

    IEnumerator Fade(float from, float to, bool isTitle)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, fadeTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(
                from, to, elapsed / duration
            );

            if (isTitle)
                titleGroup.alpha = alpha;
            else
                background.color =
                    new Color(0f, 0f, 0f, alpha);

            yield return null;
        }

        if (isTitle)
            titleGroup.alpha = to;
        else
            background.color = new Color(0f, 0f, 0f, to);
    }
}