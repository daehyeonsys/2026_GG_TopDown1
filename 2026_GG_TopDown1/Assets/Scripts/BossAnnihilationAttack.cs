using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossAnnihilationAttack : MonoBehaviour
{
    [Header("보스 애니메이션")]
    public BossIdle bossIdle;
    public SpriteRenderer bossRenderer;
    public Sprite[] attackSprites;
    public float frameTime = 0.2f;

    [Header("보스 체력")]
    public Damageable bossHealth;

    [Header("플레이어")]
    public Transform player;
    public PlayerStats playerStats;

    [Header("전체 공격 범위")]
    public Transform arenaCenter;
    public Vector2 arenaSize = new Vector2(20f, 12f);

    [Header("안전 구역")]
    public Transform[] safePoints;
    public Vector2 safeSize = new Vector2(3f, 3f);

    [Header("공격 프리팹")]
    public GameObject warningPrefab;
    public GameObject annihilationPrefab;

    [Header("공격 설정")]
    public int damage = 4;
    public float warningTime = 3f;
    public float attackDuration = 1f;

    private bool attacking = false;

    private List<GameObject> spawnedObjects =
        new List<GameObject>();

    bool CanAttack()
    {
        if (GameData.hp <= 0)
            return false;

        if (bossHealth != null && bossHealth.IsDead)
            return false;

        return true;
    }

    public IEnumerator Attack()
    {
        Debug.Log("[섬멸] 공격 호출 성공");

        if (attacking || !CanAttack())
            yield break;

        if (arenaCenter == null)
        {
            Debug.LogError("[섬멸] Arena Center 연결 필요");
            yield break;
        }

        if (warningPrefab == null)
        {
            Debug.LogError("[섬멸] Warning Prefab 연결 필요");
            yield break;
        }

        if (player == null || playerStats == null)
        {
            Debug.LogError("[섬멸] Player 연결 필요");
            yield break;
        }

        attacking = true;

        ClearEffects();

        if (bossIdle != null)
            bossIdle.enabled = false;

        // 전체 공격 범위 설정
        Vector2 center = arenaCenter.position;

        float width = Mathf.Max(1f, arenaSize.x);
        float height = Mathf.Max(1f, arenaSize.y);

        float left = center.x - width / 2f;
        float right = center.x + width / 2f;
        float bottom = center.y - height / 2f;
        float top = center.y + height / 2f;

        float safeWidth = Mathf.Clamp(
            safeSize.x, 0.1f, width * 0.9f);

        float safeHeight = Mathf.Clamp(
            safeSize.y, 0.1f, height * 0.9f);

        // 안전 구역 후보 수집
        List<Transform> available =
            new List<Transform>();

        if (safePoints != null)
        {
            foreach (Transform point in safePoints)
            {
                if (point != null)
                    available.Add(point);
            }
        }

        // 안전 구역 미연결 시 맵 중앙 사용
        Vector2 safeCenter = center;

        if (available.Count > 0)
        {
            safeCenter = available[
                Random.Range(0, available.Count)].position;
        }
        else
        {
            Debug.LogWarning(
                "[섬멸] 안전 구역 미연결: 중앙 사용");
        }

        // 안전 구역을 공격 범위 내부로 제한
        safeCenter.x = Mathf.Clamp(
            safeCenter.x,
            left + safeWidth / 2f,
            right - safeWidth / 2f);

        safeCenter.y = Mathf.Clamp(
            safeCenter.y,
            bottom + safeHeight / 2f,
            top - safeHeight / 2f);

        float safeLeft =
            safeCenter.x - safeWidth / 2f;

        float safeRight =
            safeCenter.x + safeWidth / 2f;

        float safeBottom =
            safeCenter.y - safeHeight / 2f;

        float safeTop =
            safeCenter.y + safeHeight / 2f;

        Rect arenaRect = Rect.MinMaxRect(
            left, bottom, right, top);

        Rect safeRect = Rect.MinMaxRect(
            safeLeft, safeBottom,
            safeRight, safeTop);

        // 안전 구역을 제외한 4개 공격 영역
        List<Rect> attackRects =
            new List<Rect>();

        AddRect(
            attackRects,
            left, bottom,
            safeLeft, top);

        AddRect(
            attackRects,
            safeRight, bottom,
            right, top);

        AddRect(
            attackRects,
            safeLeft, safeTop,
            safeRight, top);

        AddRect(
            attackRects,
            safeLeft, bottom,
            safeRight, safeBottom);

        Debug.Log("[섬멸] 경고 발판 생성");

        // 빨간색 경고 발판 생성
        foreach (Rect rect in attackRects)
        {
            SpawnEffect(
                warningPrefab,
                rect,
                new Color(1f, 0.1f, 0.1f, 0.45f),
                5);
        }

        float elapsed = 0f;

        // 공격 준비 애니메이션
        while (elapsed < warningTime)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, warningTime));

            if (progress < 0.33f)
                SetFrame(0);
            else if (progress < 0.66f)
                SetFrame(1);
            else
                SetFrame(2);

            float alpha = Mathf.Lerp(
                0.35f, 0.8f, progress);

            foreach (GameObject obj in spawnedObjects)
            {
                if (obj == null)
                    continue;

                SpriteRenderer sr =
                    obj.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.color = new Color(
                        1f, 0.1f, 0.1f, alpha);
                }
            }

            yield return null;
        }

        if (!CanAttack())
        {
            FinishAttack();
            yield break;
        }

        // 경고 발판 제거
        ClearEffects();

        // 공격 발동 애니메이션
        SetFrame(3);

        Debug.Log("[섬멸] 공격 발동!");

        // 공격 효과 미연결 시 경고 프리팹 사용
        GameObject effectPrefab =
            annihilationPrefab != null
            ? annihilationPrefab
            : warningPrefab;

        foreach (Rect rect in attackRects)
        {
            SpawnEffect(
                effectPrefab,
                rect,
                new Color(1f, 0.25f, 0.1f, 0.85f),
                6);
        }

        bool playerHit = false;

        elapsed = 0f;

        // 공격 유지 및 피해 판정
        while (elapsed < attackDuration)
        {
            if (!CanAttack())
                break;

            elapsed += Time.deltaTime;

            SetFrame(3);

            Vector2 playerPosition = player.position;

            bool insideArena =
                arenaRect.Contains(playerPosition);

            bool insideSafe =
                safeRect.Contains(playerPosition);

            if (!playerHit &&
                insideArena &&
                !insideSafe)
            {
                playerHit = true;

                playerStats.Damage(damage);

                Debug.Log("[섬멸] 플레이어 피해: " + damage);
            }

            yield return null;
        }

        ClearEffects();

        // 공격 종료 애니메이션
        if (CanAttack())
        {
            SetFrame(4);

            yield return new WaitForSeconds(frameTime);
        }

        FinishAttack();

        Debug.Log("[섬멸] 공격 종료");
    }

    void AddRect(
        List<Rect> rects,
        float xMin,
        float yMin,
        float xMax,
        float yMax)
    {
        if (xMax <= xMin || yMax <= yMin)
            return;

        rects.Add(Rect.MinMaxRect(
            xMin, yMin, xMax, yMax));
    }

    void SpawnEffect(
        GameObject prefab,
        Rect rect,
        Color color,
        int order)
    {
        Vector3 position = new Vector3(
            rect.center.x,
            rect.center.y,
            arenaCenter.position.z);

        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.identity);

        obj.SetActive(true);

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            Vector2 spriteSize = sr.sprite.bounds.size;

            obj.transform.localScale = new Vector3(
                rect.width /
                Mathf.Max(0.01f, spriteSize.x),

                rect.height /
                Mathf.Max(0.01f, spriteSize.y),

                1f);

            sr.enabled = true;
            sr.color = color;
            sr.sortingOrder = order;
        }
        else
        {
            Debug.LogError(
                "[섬멸] 프리팹 SpriteRenderer 확인");
        }

        spawnedObjects.Add(obj);
    }

    void SetFrame(int index)
    {
        if (bossRenderer == null ||
            attackSprites == null ||
            attackSprites.Length == 0)
            return;

        index = Mathf.Clamp(
            index, 0, attackSprites.Length - 1);

        if (attackSprites[index] != null)
            bossRenderer.sprite = attackSprites[index];
    }

    void ClearEffects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                Destroy(obj);
            }
        }

        spawnedObjects.Clear();
    }

    void FinishAttack()
    {
        ClearEffects();

        attacking = false;

        if (bossIdle != null && CanAttack())
            bossIdle.enabled = true;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        ClearEffects();
        attacking = false;
    }

    void OnDrawGizmosSelected()
    {
        if (arenaCenter != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireCube(
                arenaCenter.position,
                new Vector3(
                    arenaSize.x,
                    arenaSize.y,
                    0.1f));
        }

        if (safePoints == null)
            return;

        Gizmos.color = Color.green;

        foreach (Transform point in safePoints)
        {
            if (point != null)
            {
                Gizmos.DrawWireCube(
                    point.position,
                    new Vector3(
                        safeSize.x,
                        safeSize.y,
                        0.1f));
            }
        }
    }
}