using UnityEngine;
using System.Collections;

public class BossIntro : MonoBehaviour
{
    [Header("카메라")]
    public Camera mainCamera;
    public Transform controlCenterFocus;
    public Transform battleCameraPoint;

    [Header("플레이어")]
    public Transform player;
    public Rigidbody2D playerRb;
    public TopDownPlayerFixed playerMovement;
    public PlayerCombat playerCombat;

    [Header("대화 시스템")]
    public DialogueBox dialogueBox;
    public DialogueLine[] introLines;

    [Header("보스 등장 대사")]
    public DialogueLine[] bossLines;
    public float bossDialogueDelay = 0.7f;

    [Header("보스")]
    public GameObject boss;
    public Transform bossVisual;
    public Transform bossLandingPoint;
    public BossIdle bossIdle;

    [Header("카메라 연출 설정")]
    public float focusZoom = 3f;
    public float playerZoom = 3f;
    public float battleZoom = 8f;
    public float cameraMoveTime = 1.5f;

    [Header("낙하 설정")]
    public float fallHeight = 12f;
    public float fallTime = 0.45f;

    [Header("착지 충격")]
    public float shakeTime = 0.4f;
    public float shakePower = 0.2f;

    public ParticleSystem landingDust;
    public LandingShockwave landingShockwave;

    [Header("착지 먼지 설정")]
    public int dustCount = 25;
    public float dustLifetime = 0.8f;

    [Header("착지 효과음")]
    public AudioSource audioSource;
    public AudioClip landingSound;

    [Header("보스 UI")]
    public GameObject bossHealthUI;

    public bool introFinished = false;

    private bool movementWasEnabled;
    private bool combatWasEnabled;
    private bool dustPlayed = false;

    void Start()
    {
        introFinished = false;
        dustPlayed = false;

        if (landingDust != null)
        {
            var main = landingDust.main;

            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = dustLifetime;

            var emission = landingDust.emission;
            emission.enabled = false;

            landingDust.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        boss.SetActive(false);

        if (bossHealthUI != null)
            bossHealthUI.SetActive(false);

        StartCoroutine(IntroSequence());
    }

    IEnumerator IntroSequence()
    {
        // 플레이어 조작 제한
        movementWasEnabled = playerMovement.enabled;
        combatWasEnabled = playerCombat.enabled;

        playerMovement.enabled = false;
        playerCombat.enabled = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(0.8f);

        // 중앙 제어 장치로 카메라 이동
        yield return MoveCamera(
            controlCenterFocus.position,
            focusZoom
        );

        yield return new WaitForSeconds(0.5f);

        // 카이의 독백
        if (dialogueBox != null &&
            introLines != null &&
            introLines.Length > 0)
        {
            dialogueBox.Show(introLines);

            yield return new WaitUntil(
                () => !dialogueBox.isOpen
            );
        }

        // 카이에게 카메라 복귀
        yield return MoveCamera(
            player.position,
            playerZoom
        );

        yield return new WaitForSeconds(0.6f);

        // 보스전 전체 화면 전환
        yield return MoveCamera(
            battleCameraPoint.position,
            battleZoom
        );

        yield return new WaitForSeconds(0.4f);

        // 보스 착지 위치 설정
        boss.transform.position =
            bossLandingPoint.position;

        Vector3 landingPosition =
            bossVisual.localPosition;

        if (bossIdle != null)
            bossIdle.enabled = false;

        Vector3 startPosition =
            landingPosition + Vector3.up * fallHeight;

        bossVisual.localPosition = startPosition;

        boss.SetActive(true);

        // 보스 낙하
        float elapsed = 0f;

        while (elapsed < fallTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / fallTime
            );

            t = t * t;

            bossVisual.localPosition =
                Vector3.Lerp(
                    startPosition,
                    landingPosition,
                    t
                );

            yield return null;
        }

        bossVisual.localPosition = landingPosition;

        // 착지 먼지
        PlayLandingDust();

        // 착지 충격파
        if (landingShockwave != null)
            landingShockwave.Play();

        // 착지 효과음
        if (audioSource != null &&
            landingSound != null)
        {
            audioSource.PlayOneShot(landingSound);
        }

        // 카메라 흔들림
        yield return StartCoroutine(ShakeCamera());

        // 보스 대기 애니메이션 시작
        if (bossIdle != null)
            bossIdle.enabled = true;

        yield return new WaitForSeconds(
            bossDialogueDelay
        );

        // 센티널-07 등장 대화
        if (dialogueBox != null &&
            bossLines != null &&
            bossLines.Length > 0)
        {
            dialogueBox.Show(bossLines);

            yield return new WaitUntil(
                () => !dialogueBox.isOpen
            );
        }

        // 대화 종료 후 잠시 대기
        yield return new WaitForSeconds(0.3f);

        // 보스 체력바 표시
        if (bossHealthUI != null)
            bossHealthUI.SetActive(true);

        // 플레이어 조작 활성화
        playerMovement.enabled = movementWasEnabled;
        playerCombat.enabled = combatWasEnabled;

        // 보스전 시작
        introFinished = true;
    }

    void PlayLandingDust()
    {
        if (dustPlayed)
            return;

        if (landingDust == null)
        {
            Debug.LogError("LandingDust 연결 안 됨");
            return;
        }

        dustPlayed = true;

        landingDust.gameObject.SetActive(true);

        landingDust.Stop(true,
            ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = landingDust.main;

        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = dustLifetime;

        main.simulationSpace =
            ParticleSystemSimulationSpace.World;

        main.cullingMode =
            ParticleSystemCullingMode.AlwaysSimulate;

        var emission = landingDust.emission;
        emission.enabled = false;

        landingDust.Play();
        landingDust.Emit(dustCount);

        Debug.Log(
            "착지 먼지 생성 완료 / 파티클 수: "
            + landingDust.particleCount
        );

        StartCoroutine(ClearLandingDust());
    }

    IEnumerator ClearLandingDust()
    {
        yield return new WaitForSeconds(
            dustLifetime + 0.1f
        );

        if (landingDust != null)
        {
            landingDust.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    IEnumerator MoveCamera(Vector3 target, float zoom)
    {
        Vector3 start =
            mainCamera.transform.position;

        target.z = start.z;

        float startZoom =
            mainCamera.orthographicSize;

        float elapsed = 0f;

        while (elapsed < cameraMoveTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / cameraMoveTime
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position =
                Vector3.Lerp(start, target, t);

            mainCamera.orthographicSize =
                Mathf.Lerp(startZoom, zoom, t);

            yield return null;
        }

        mainCamera.transform.position = target;
        mainCamera.orthographicSize = zoom;
    }

    IEnumerator ShakeCamera()
    {
        Vector3 originalPosition =
            mainCamera.transform.position;

        float elapsed = 0f;

        while (elapsed < shakeTime)
        {
            elapsed += Time.deltaTime;

            float strength = shakePower *
                (1f - Mathf.Clamp01(elapsed / shakeTime));

            Vector2 offset =
                Random.insideUnitCircle * strength;

            mainCamera.transform.position =
                originalPosition +
                new Vector3(offset.x, offset.y, 0f);

            yield return null;
        }

        mainCamera.transform.position =
            originalPosition;
    }
}