using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class BossDeathController : MonoBehaviour
{
    [Header("보스 시스템")]
    public BossIntro bossIntro;
    public BossAttackManager bossAttackManager;
    public GameObject bossHealthBarRoot;

    [Header("사망 영상")]
    public VideoPlayer videoPlayer;
    public GameObject bossDeathCanvas;
    public RawImage deathVideoImage;
    public Image fadePanel;

    [Header("페이드 설정")]
    public float gameFadeOut = 1f;
    public float blackScreenTime = 0.3f;
    public float videoFadeIn = 1f;
    public float videoFadeOut = 1f;
    public float gameFadeIn = 2f;

    private Damageable bossHealth;
    private bool deathStarted;
    private bool videoEnded;

    void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.Stop();
        }

        SetupFadePanel();

        if (deathVideoImage != null)
            deathVideoImage.gameObject.SetActive(false);

        if (bossDeathCanvas != null)
            bossDeathCanvas.SetActive(false);
    }

    // 페이드 화면 전체 크기로 설정
    void SetupFadePanel()
    {
        if (fadePanel == null || bossDeathCanvas == null)
            return;

        RectTransform rect = fadePanel.rectTransform;

        rect.SetParent(bossDeathCanvas.transform, false);

        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        rect.SetAsLastSibling();

        fadePanel.raycastTarget = false;

        SetFade(0f);
    }

    void Update()
    {
        if (deathStarted || bossIntro == null ||
            !bossIntro.introFinished)
            return;

        if (IsBossDead())
            PlayBossDeath();
    }

    bool IsBossDead()
    {
        if (bossIntro == null || bossIntro.boss == null)
            return false;

        if (bossHealth == null)
            bossHealth =
                bossIntro.boss.GetComponent<Damageable>();

        return bossHealth != null &&
               bossHealth.IsDead &&
               bossHealth.currentHp <= 0;
    }

    public void PlayBossDeath()
    {
        if (deathStarted || !IsBossDead())
            return;

        deathStarted = true;

        StartCoroutine(DeathSequence());
    }

    // 보스 체력바 제거
    void HideBossHealthUI()
    {
        if (bossIntro.bossHealthUI != null)
            bossIntro.bossHealthUI.SetActive(false);

        if (bossHealthBarRoot != null)
            bossHealthBarRoot.SetActive(false);
    }

    IEnumerator DeathSequence()
    {
        bossIntro.introFinished = false;

        if (bossAttackManager != null)
            bossAttackManager.EndBattle();

        if (bossIntro.bossIdle != null)
            bossIntro.bossIdle.enabled = false;

        HideBossHealthUI();

        // 플레이어 조작 제한
        var movement = bossIntro.playerMovement;
        var combat = bossIntro.playerCombat;
        var dialogue = bossIntro.dialogueBox;

        bool moveEnabled = movement != null && movement.enabled;
        bool combatEnabled = combat != null && combat.enabled;
        bool dialogueEnabled = dialogue != null && dialogue.enabled;

        if (movement != null) movement.enabled = false;
        if (combat != null) combat.enabled = false;
        if (dialogue != null) dialogue.enabled = false;

        if (bossIntro.playerRb != null)
            bossIntro.playerRb.linearVelocity = Vector2.zero;

        float previousTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        if (bossDeathCanvas != null &&
            deathVideoImage != null &&
            fadePanel != null)
        {
            SetupFadePanel();

            deathVideoImage.gameObject.SetActive(false);
            fadePanel.gameObject.SetActive(true);

            bossDeathCanvas.SetActive(true);

            // 게임 화면 암전
            yield return Fade(0f, 1f, gameFadeOut);

            // 보스 제거
            if (bossIntro.boss != null)
                bossIntro.boss.SetActive(false);

            HideBossHealthUI();

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, blackScreenTime));

            // 영상 재생
            yield return PlayVideo();

            SetFade(1f);

            deathVideoImage.gameObject.SetActive(false);

            // 게임 화면 복귀
            yield return Fade(1f, 0f, gameFadeIn);

            bossDeathCanvas.SetActive(false);
        }
        else
        {
            Debug.LogError("보스 사망 영상 UI 연결 확인");

            if (bossIntro.boss != null)
                bossIntro.boss.SetActive(false);
        }

        HideBossHealthUI();

        Time.timeScale = previousTimeScale;

        // 플레이어 조작 복구
        if (GameData.hp > 0)
        {
            if (movement != null)
                movement.enabled = moveEnabled;

            if (combat != null)
                combat.enabled = combatEnabled;

            if (dialogue != null)
                dialogue.enabled = dialogueEnabled;
        }

        Debug.Log("[보스 사망] 연출 종료");
    }

    IEnumerator PlayVideo()
    {
        if (videoPlayer == null || videoPlayer.clip == null)
        {
            Debug.LogError("사망 영상 연결 확인");
            yield break;
        }

        videoEnded = false;

        SetFade(1f);

        videoPlayer.Stop();
        videoPlayer.isLooping = false;

        videoPlayer.timeUpdateMode =
            VideoTimeUpdateMode.UnscaledGameTime;

        if (videoPlayer.targetTexture != null)
            deathVideoImage.texture = videoPlayer.targetTexture;

        deathVideoImage.color = Color.white;

        videoPlayer.loopPointReached += VideoFinished;
        videoPlayer.errorReceived += VideoError;

        videoPlayer.Prepare();

        float timeout = Time.realtimeSinceStartup + 10f;

        while (!videoPlayer.isPrepared &&
               !videoEnded &&
               Time.realtimeSinceStartup < timeout)
        {
            yield return null;
        }

        if (videoPlayer.isPrepared && !videoEnded)
        {
            videoPlayer.Play();

            timeout = Time.realtimeSinceStartup + 5f;

            while (videoPlayer.frame < 0 &&
                   !videoEnded &&
                   Time.realtimeSinceStartup < timeout)
            {
                yield return null;
            }

            if (videoPlayer.frame >= 0 && !videoEnded)
            {
                deathVideoImage.gameObject.SetActive(true);

                float length = (float)videoPlayer.clip.length;

                float fadeIn = Mathf.Clamp(
                    videoFadeIn, 0f, length / 2f);

                float fadeOut = Mathf.Clamp(
                    videoFadeOut, 0f, length / 2f);

                timeout =
                    Time.realtimeSinceStartup + length + 10f;

                while (!videoEnded &&
                       Time.realtimeSinceStartup < timeout)
                {
                    float time = (float)videoPlayer.time;

                    float alpha = fadeIn > 0f
                        ? 1f - Mathf.Clamp01(time / fadeIn)
                        : 0f;

                    if (fadeOut > 0f)
                    {
                        alpha = Mathf.Max(alpha,
                            1f - Mathf.Clamp01(
                                (length - time) / fadeOut));
                    }

                    SetFade(alpha);

                    yield return null;
                }
            }
            else
            {
                Debug.LogWarning("영상 첫 프레임 출력 실패");
            }
        }
        else
        {
            Debug.LogWarning("사망 영상 준비 실패");
        }

        SetFade(1f);

        videoPlayer.loopPointReached -= VideoFinished;
        videoPlayer.errorReceived -= VideoError;

        videoPlayer.Stop();
    }

    void VideoFinished(VideoPlayer source)
    {
        videoEnded = true;
    }

    void VideoError(VideoPlayer source, string message)
    {
        videoEnded = true;
        Debug.LogError(message);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float elapsed = 0f;

        SetFade(from);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            SetFade(Mathf.Lerp(
                from, to, Mathf.Clamp01(elapsed / duration)));

            yield return null;
        }

        SetFade(to);
    }

    void SetFade(float alpha)
    {
        if (fadePanel != null)
        {
            fadePanel.color = new Color(
                0f, 0f, 0f, Mathf.Clamp01(alpha));
        }
    }

    void OnDestroy()
    {
        if (videoPlayer == null)
            return;

        videoPlayer.loopPointReached -= VideoFinished;
        videoPlayer.errorReceived -= VideoError;
    }
}