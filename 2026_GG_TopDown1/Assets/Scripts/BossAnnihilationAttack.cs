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

    [Header("전투 구역")]
    public Transform arenaCenter;
    public Vector2 arenaSize = new Vector2(20f, 12f);

    [Header("안전 구역")]
    public Transform[] safePoints;
    public Vector2 safeSize = new Vector2(3f, 3f);

    [Header("공격 프리팹")]
    public GameObject warningPrefab;
    public GameObject annihilationPrefab;

    [Header("플라즈마 이펙트 설정")]
    public GameObject plasmaEffectPrefab;

    public Vector2 plasmaTileSize =
        new Vector2(3f, 3f);

    public int effectSortingOrder = 6;

    [Header("공격 설정")]
    public int damage = 4;
    public float warningTime = 3f;
    public float attackDuration = 1f;

    private bool attacking;

    private List<GameObject> spawnedObjects =
        new List<GameObject>();

    bool CanAttack()
    {
        return GameData.hp > 0 &&
               bossHealth != null &&
               !bossHealth.IsDead;
    }

    public IEnumerator Attack()
    {
        Debug.Log("[섬멸] 공격 호출 성공");

        if (attacking || !CanAttack())
            yield break;

        if (arenaCenter == null ||
            player == null ||
            playerStats == null ||
            warningPrefab == null ||
            plasmaEffectPrefab == null)
        {
            Debug.LogError(
                "섬멸 공격 Inspector 연결 확인"
            );

            yield break;
        }

        AnnihilationEffect effectScript =
            plasmaEffectPrefab
                .GetComponent<AnnihilationEffect>();

        if (effectScript == null ||
            effectScript.effectSprites == null ||
            effectScript.effectSprites.Length == 0)
        {
            Debug.LogError(
                "플라즈마 프리팹 스크립트 및 스프라이트 확인"
            );

            yield break;
        }

        attacking = true;

        ClearEffects();

        if (bossIdle != null)
            bossIdle.enabled = false;

        // 전투 구역 계산
        Rect arena = new Rect(
            arenaCenter.position.x - arenaSize.x / 2f,
            arenaCenter.position.y - arenaSize.y / 2f,
            arenaSize.x,
            arenaSize.y
        );

        // 안전 구역 선택
        Rect safe = GetSafeArea(arena);

        // 안전 구역을 제외한 공격 범위 계산
        List<Rect> attackAreas =
            GetAttackAreas(arena, safe);

        // 1. 경고 발판 생성
        List<GameObject> warnings =
            new List<GameObject>();

        foreach (Rect area in attackAreas)
        {
            GameObject warning = SpawnArea(
                warningPrefab,
                area,
                new Color(1f, 0.05f, 0.05f, 0.35f),
                5
            );

            warnings.Add(warning);
        }

        // 2. 보스 에너지 충전
        float elapsed = 0f;

        while (elapsed < warningTime)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, warningTime)
            );

            int frame = Mathf.Min(
                2,
                Mathf.FloorToInt(progress * 3f)
            );

            SetFrame(frame);

            float alpha = Mathf.Lerp(
                0.35f,
                0.8f,
                progress
            );

            foreach (GameObject warning in warnings)
            {
                if (warning == null)
                    continue;

                SpriteRenderer sr =
                    warning.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.color = new Color(
                        1f, 0.05f, 0.05f, alpha
                    );
                }
            }

            yield return null;
        }

        // 경고 발판 제거
        foreach (GameObject warning in warnings)
        {
            RemoveObject(warning);
        }

        // 3. 보스 공격 발동
        SetFrame(3);

        Debug.Log("[섬멸] 플라즈마 방출");

        // 공격 구역 전체에 플라즈마 생성
        foreach (Rect area in attackAreas)
        {
            SpawnPlasmaArea(area);
        }

        // 4. 플레이어 피해 판정
        Vector2 playerPosition = player.position;

        if (arena.Contains(playerPosition) &&
            !safe.Contains(playerPosition))
        {
            playerStats.Damage(damage);

            Debug.Log(
                "[섬멸] 플레이어 피해: " + damage
            );
        }

        // 이펙트가 끝까지 재생되도록 대기
        float animationDuration =
            effectScript.effectSprites.Length *
            Mathf.Max(0.01f, effectScript.frameTime);

        float duration = Mathf.Max(
            attackDuration,
            animationDuration
        );

        elapsed = 0f;

        while (elapsed < duration)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            elapsed += Time.deltaTime;

            SetFrame(3);

            yield return null;
        }

        ClearEffects();

        // 5. 보스 공격 종료
        SetFrame(4);

        yield return new WaitForSeconds(frameTime);

        FinishAttack();

        Debug.Log("[섬멸] 공격 종료");
    }

    // 안전 구역 무작위 선택
    Rect GetSafeArea(Rect arena)
    {
        Vector2 center = arena.center;

        List<Transform> validPoints =
            new List<Transform>();

        if (safePoints != null)
        {
            foreach (Transform point in safePoints)
            {
                if (point != null)
                    validPoints.Add(point);
            }
        }

        if (validPoints.Count > 0)
        {
            int index = Random.Range(
                0,
                validPoints.Count
            );

            center = validPoints[index].position;
        }

        float width = Mathf.Clamp(
            safeSize.x, 0.01f, arena.width
        );

        float height = Mathf.Clamp(
            safeSize.y, 0.01f, arena.height
        );

        center.x = Mathf.Clamp(
            center.x,
            arena.xMin + width / 2f,
            arena.xMax - width / 2f
        );

        center.y = Mathf.Clamp(
            center.y,
            arena.yMin + height / 2f,
            arena.yMax - height / 2f
        );

        return new Rect(
            center.x - width / 2f,
            center.y - height / 2f,
            width,
            height
        );
    }

    // 안전 구역을 제외한 4개 영역 계산
    List<Rect> GetAttackAreas(
        Rect arena,
        Rect safe)
    {
        List<Rect> areas = new List<Rect>();

        // 왼쪽
        AddArea(
            areas,
            arena.xMin,
            arena.yMin,
            safe.xMin - arena.xMin,
            arena.height
        );

        // 오른쪽
        AddArea(
            areas,
            safe.xMax,
            arena.yMin,
            arena.xMax - safe.xMax,
            arena.height
        );

        // 위쪽
        AddArea(
            areas,
            safe.xMin,
            safe.yMax,
            safe.width,
            arena.yMax - safe.yMax
        );

        // 아래쪽
        AddArea(
            areas,
            safe.xMin,
            arena.yMin,
            safe.width,
            safe.yMin - arena.yMin
        );

        return areas;
    }

    void AddArea(
        List<Rect> areas,
        float x,
        float y,
        float width,
        float height)
    {
        if (width > 0.01f && height > 0.01f)
        {
            areas.Add(
                new Rect(x, y, width, height)
            );
        }
    }

    // 공격 영역 내부에 플라즈마 반복 배치
    void SpawnPlasmaArea(Rect area)
    {
        float tileWidth =
            Mathf.Max(0.1f, plasmaTileSize.x);

        float tileHeight =
            Mathf.Max(0.1f, plasmaTileSize.y);

        int columns = Mathf.Max(
            1,
            Mathf.CeilToInt(area.width / tileWidth)
        );

        int rows = Mathf.Max(
            1,
            Mathf.CeilToInt(area.height / tileHeight)
        );

        float width = area.width / columns;
        float height = area.height / rows;

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Rect tile = new Rect(
                    area.xMin + x * width,
                    area.yMin + y * height,
                    width,
                    height
                );

                GameObject effect = SpawnArea(
                    plasmaEffectPrefab,
                    tile,
                    Color.white,
                    effectSortingOrder
                );

                SpriteRenderer sr =
                    effect.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    // 반복되는 모양을 자연스럽게 변경
                    sr.flipX = Random.value > 0.5f;
                    sr.flipY = Random.value > 0.5f;
                }
            }
        }
    }

    // 영역 크기에 맞춰 이펙트 생성
    GameObject SpawnArea(
        GameObject prefab,
        Rect area,
        Color color,
        int sortingOrder)
    {
        Vector3 position = new Vector3(
            area.center.x,
            area.center.y,
            arenaCenter.position.z
        );

        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.identity
        );

        obj.SetActive(true);

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            Vector2 spriteSize =
                sr.sprite.bounds.size;

            obj.transform.localScale =
                new Vector3(
                    area.width /
                    Mathf.Max(0.01f, spriteSize.x),

                    area.height /
                    Mathf.Max(0.01f, spriteSize.y),

                    1f
                );

            sr.color = color;
            sr.sortingOrder = sortingOrder;
            sr.enabled = true;
        }

        spawnedObjects.Add(obj);

        return obj;
    }

    // 보스 스프라이트 변경
    void SetFrame(int index)
    {
        if (bossRenderer == null ||
            attackSprites == null ||
            index < 0 ||
            index >= attackSprites.Length)
            return;

        if (attackSprites[index] != null)
        {
            bossRenderer.sprite =
                attackSprites[index];
        }
    }

    // 개별 이펙트 제거
    void RemoveObject(GameObject obj)
    {
        spawnedObjects.Remove(obj);

        if (obj != null)
        {
            obj.SetActive(false);
            Destroy(obj);
        }
    }

    // 전체 이펙트 제거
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

    // 공격 종료
    void FinishAttack()
    {
        ClearEffects();

        attacking = false;

        if (bossIdle != null && CanAttack())
        {
            bossIdle.enabled = true;
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();

        ClearEffects();

        attacking = false;
    }

    // Scene 창에서 범위 확인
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
                    0.1f
                )
            );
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
                        0.1f
                    )
                );
            }
        }
    }
}