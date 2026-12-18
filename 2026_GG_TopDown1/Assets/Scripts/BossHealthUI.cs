using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class BossHealthUI : MonoBehaviour
{
    [Header("보스 정보")]
    public Damageable bossHealth;
    public BossIntro bossIntro;
    public DialogueBox dialogueBox;

    [Header("폰트")]
    public TMP_FontAsset fontAsset;

    [Header("보스 이름")]
    public string bossName = "센티널-07";
    public string subTitle = "MILITARY UNIT - SENTINEL SERIES";

    [Header("UI 위치 및 크기")]
    public float barWidth = 1100f;
    public float barHeight = 24f;
    public float bottomOffset = 80f;

    [Header("UI 색상")]
    public Color backgroundColor = new Color32(68, 59, 54, 255);
    public Color healthColor = new Color32(200, 61, 50, 255);
    public Color delayedColor = new Color32(213, 160, 82, 255);
    public Color borderColor = new Color32(136, 118, 106, 255);
    public Color textColor = new Color32(238, 229, 217, 255);

    [Header("체력바 애니메이션")]
    public float delayedFillSpeed = 0.8f;
    public float damageDelay = 0.35f;

    private GameObject uiCanvas;

    private RectTransform panel;
    private RectTransform hpFill;
    private RectTransform hpDelayedFill;

    private TextMeshProUGUI hpText;

    private float previousRatio = 1f;
    private float delayedRatio = 1f;
    private float delayTimer;

    private bool battleStarted;

    void Start()
    {
        if (bossIntro == null)
            bossIntro = GetComponent<BossIntro>();

        if (bossHealth == null)
        {
            Debug.LogError("[보스 체력바] Boss Health 연결 필요");
            enabled = false;
            return;
        }

        CreateHealthUI();

        previousRatio = GetHpRatio();
        delayedRatio = previousRatio;

        UpdateFill(hpFill, previousRatio);
        UpdateFill(hpDelayedFill, delayedRatio);
        UpdateHPText();

        HideHealthUI();
    }

    void Update()
    {
        if (panel == null)
            return;

        // 보스 사망 또는 제거 시 체력바 숨기기
        if (bossHealth == null ||
            bossHealth.IsDead ||
            bossHealth.currentHp <= 0)
        {
            HideHealthUI();
            return;
        }

        // 등장 연출이 끝나기 전에는 숨기기
        if (bossIntro == null ||
            !bossIntro.introFinished)
        {
            HideHealthUI();
            return;
        }

        // 첫 전투 시작 시 대화 종료 확인
        if (!battleStarted)
        {
            if (dialogueBox != null && dialogueBox.isOpen)
                return;

            battleStarted = true;

            Debug.Log("[보스 체력바] 활성화");
        }

        if (!panel.gameObject.activeSelf)
            panel.gameObject.SetActive(true);

        float currentRatio = GetHpRatio();

        // 실제 체력 즉시 반영
        UpdateFill(hpFill, currentRatio);

        // 피해 감지
        if (currentRatio < previousRatio)
            delayTimer = damageDelay;

        // 체력 회복
        if (delayedRatio < currentRatio)
        {
            delayedRatio = currentRatio;
        }
        else if (delayTimer > 0f)
        {
            delayTimer -= Time.unscaledDeltaTime;
        }
        else
        {
            delayedRatio = Mathf.MoveTowards(
                delayedRatio,
                currentRatio,
                delayedFillSpeed * Time.unscaledDeltaTime
            );
        }

        UpdateFill(hpDelayedFill, delayedRatio);
        UpdateHPText();

        previousRatio = currentRatio;
    }

    // 체력바 숨기기
    public void HideHealthUI()
    {
        if (panel != null && panel.gameObject.activeSelf)
            panel.gameObject.SetActive(false);
    }

    // 체력바 자동 생성
    void CreateHealthUI()
    {
        uiCanvas = new GameObject(
            "BossHealthCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler)
        );

        Canvas canvas = uiCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = uiCanvas.GetComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // 전체 패널
        panel = CreateRect("BossHealthPanel", uiCanvas.transform);

        panel.anchorMin = new Vector2(0.5f, 0f);
        panel.anchorMax = new Vector2(0.5f, 0f);
        panel.pivot = new Vector2(0.5f, 0f);
        panel.sizeDelta = new Vector2(barWidth, 100f);
        panel.anchoredPosition = new Vector2(0f, bottomOffset);

        // 외곽 테두리
        RectTransform border =
            CreateImage("HPBorder", panel, borderColor);

        SetBottomStretch(border, barHeight, 0f);

        // 체력바 배경
        RectTransform background =
            CreateImage("HPBackground", border, backgroundColor);

        Stretch(background, 2f);

        // 체력 표시 영역
        RectTransform fillArea =
            CreateRect("FillArea", background);

        Stretch(fillArea, 2f);

        // 피해 잔상
        hpDelayedFill =
            CreateImage("HPDelayedFill", fillArea, delayedColor);

        UpdateFill(hpDelayedFill, 1f);

        // 실제 체력
        hpFill = CreateImage("HPFill", fillArea, healthColor);

        UpdateFill(hpFill, 1f);

        // 보스 이름
        TextMeshProUGUI nameText = CreateText(
            "BossName", panel, bossName, 32f,
            TextAlignmentOptions.BottomLeft
        );

        nameText.fontStyle = FontStyles.Bold;

        SetBottomStretch(
            nameText.rectTransform, 38f, barHeight + 8f);

        // 보스 부제목
        TextMeshProUGUI subtitleText = CreateText(
            "BossSubtitle", panel, subTitle, 16f,
            TextAlignmentOptions.BottomLeft
        );

        subtitleText.color = new Color32(169, 155, 138, 255);
        subtitleText.characterSpacing = 3f;

        SetBottomStretch(
            subtitleText.rectTransform, 24f, barHeight + 48f);

        // 실시간 HP 숫자
        hpText = CreateText(
            "BossHPText", panel, "", 24f,
            TextAlignmentOptions.BottomRight
        );

        SetBottomStretch(
            hpText.rectTransform, 38f, barHeight + 8f);
    }

    RectTransform CreateRect(string objectName, Transform parent)
    {
        GameObject obj =
            new GameObject(objectName, typeof(RectTransform));

        obj.transform.SetParent(parent, false);

        return obj.GetComponent<RectTransform>();
    }

    RectTransform CreateImage(
        string objectName, Transform parent, Color color)
    {
        RectTransform rect = CreateRect(objectName, parent);

        Image image = rect.gameObject.AddComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    TextMeshProUGUI CreateText(
        string objectName,
        Transform parent,
        string content,
        float fontSize,
        TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(objectName, parent);

        TextMeshProUGUI text =
            rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (fontAsset != null)
            text.font = fontAsset;

        text.text = content;
        text.fontSize = fontSize;
        text.color = textColor;
        text.alignment = alignment;
        text.raycastTarget = false;

        return text;
    }

    void Stretch(RectTransform rect, float padding)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;

        rect.offsetMin = new Vector2(padding, padding);
        rect.offsetMax = new Vector2(-padding, -padding);
    }

    void SetBottomStretch(
        RectTransform rect, float height, float positionY)
    {
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);

        rect.sizeDelta = new Vector2(0f, height);
        rect.anchoredPosition = new Vector2(0f, positionY);
    }

    float GetHpRatio()
    {
        return Mathf.Clamp01(
            (float)bossHealth.currentHp /
            Mathf.Max(1, bossHealth.maxHp)
        );
    }

    void UpdateFill(RectTransform fill, float ratio)
    {
        if (fill == null)
            return;

        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);

        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
    }

    void UpdateHPText()
    {
        if (hpText == null || bossHealth == null)
            return;

        hpText.text =
            Mathf.Max(0, bossHealth.currentHp) +
            " / " + bossHealth.maxHp;
    }

    void OnDisable()
    {
        HideHealthUI();
    }

    void OnDestroy()
    {
        if (uiCanvas != null)
            Destroy(uiCanvas);
    }
}