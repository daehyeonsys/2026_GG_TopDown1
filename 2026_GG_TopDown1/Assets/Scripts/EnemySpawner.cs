using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("적 프리팹")]
    public GameObject normalEnemyPrefab;
    public GameObject gunnerEnemyPrefab;

    [Header("적 생성 위치")]
    public Transform[] normalSpawnPoints;
    public Transform[] gunnerSpawnPoints;

    [Header("플레이어")]
    public Transform player;
    public DialogueBox dialogueBox;

    [Header("습격 설정")]
    public float spawnDelay = 0.2f;
    public float ambushChaseRange = 100f;

    [Header("카메라 연출")]
    public Camera mainCamera;
    public Transform cameraFocus;
    public float zoomOutSize = 8f;
    public float zoomDuration = 1f;
    public float showDuration = 1.5f;

    private bool hasSpawned;

    public void SpawnEnemies()
    {
        if (hasSpawned) return;

        hasSpawned = true;
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (dialogueBox == null)
            dialogueBox = FindFirstObjectByType<DialogueBox>();

        // 플레이어 스크립트 자동 연결
        MonoBehaviour[] controls = new MonoBehaviour[]
        {
            player != null ?
                player.GetComponent<TopDownPlayerFixed>() : null,

            player != null ?
                player.GetComponent<PlayerCombat>() : null,

            player != null ?
                player.GetComponent<WeaponSystem>() : null
        };

        bool[] states = new bool[controls.Length];

        for (int i = 0; i < controls.Length; i++)
        {
            if (controls[i] == null) continue;

            states[i] = controls[i].enabled;
            controls[i].enabled = false;
        }

        if (player != null)
        {
            Rigidbody2D rb =
                player.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

        float originalTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        Transform originalParent = null;
        Vector3 originalLocalPosition = Vector3.zero;
        Vector3 originalPosition = Vector3.zero;
        float originalSize = 5f;

        if (mainCamera != null)
        {
            originalParent =
                mainCamera.transform.parent;

            originalLocalPosition =
                mainCamera.transform.localPosition;

            originalPosition =
                mainCamera.transform.position;

            originalSize =
                mainCamera.orthographicSize;

            // 카메라를 Player에서 임시 분리
            mainCamera.transform.SetParent(null, true);

            Vector3 targetPosition = originalPosition;

            if (cameraFocus != null)
            {
                targetPosition.x = cameraFocus.position.x;
                targetPosition.y = cameraFocus.position.y;
            }

            // 줌 아웃
            yield return MoveCamera(
                originalPosition,
                targetPosition,
                originalSize,
                Mathf.Max(originalSize, zoomOutSize));
        }

        // 근접형 적 등장
        foreach (Transform point in normalSpawnPoints)
        {
            Spawn(normalEnemyPrefab, point);

            yield return new WaitForSecondsRealtime(
                spawnDelay);
        }

        // 총기형 적 등장
        foreach (Transform point in gunnerSpawnPoints)
        {
            Spawn(gunnerEnemyPrefab, point);

            yield return new WaitForSecondsRealtime(
                spawnDelay);
        }

        // 적 등장 화면 유지
        yield return new WaitForSecondsRealtime(
            showDuration);

        if (mainCamera != null)
        {
            // 원래 카메라 위치로 복귀
            yield return MoveCamera(
                mainCamera.transform.position,
                originalPosition,
                mainCamera.orthographicSize,
                originalSize);

            // 카메라를 다시 Player의 자식으로 설정
            mainCamera.transform.SetParent(
                originalParent, true);

            mainCamera.transform.localPosition =
                originalLocalPosition;
        }

        // 플레이어 조작 복구
        for (int i = 0; i < controls.Length; i++)
        {
            if (controls[i] != null)
                controls[i].enabled = states[i];
        }

        Time.timeScale = originalTimeScale;
    }

    IEnumerator MoveCamera(
        Vector3 startPosition,
        Vector3 endPosition,
        float startSize,
        float endSize)
    {
        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / zoomDuration);

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position =
                Vector3.Lerp(
                    startPosition,
                    endPosition,
                    t);

            mainCamera.orthographicSize =
                Mathf.Lerp(startSize, endSize, t);

            yield return null;
        }

        mainCamera.transform.position = endPosition;
        mainCamera.orthographicSize = endSize;
    }

    void Spawn(GameObject prefab, Transform point)
    {
        if (prefab == null || point == null)
            return;

        GameObject obj = Instantiate(
            prefab,
            point.position,
            Quaternion.identity);

        obj.SetActive(true);

        Enemy enemy = obj.GetComponent<Enemy>();

        EnemyGunner gunner =
            obj.GetComponent<EnemyGunner>();

        if (enemy != null && gunner == null)
        {
            enemy.enabled = true;
            enemy.player = player;
            enemy.dialogueBox = dialogueBox;
            enemy.chaseRange = ambushChaseRange;
            enemy.patrolPoints = new Transform[0];
        }

        if (gunner != null)
        {
            if (enemy != null)
                enemy.enabled = false;

            gunner.enabled = true;
            gunner.player = player;
            gunner.dialogueBox = dialogueBox;
            gunner.chaseRange = ambushChaseRange;
        }
    }
}