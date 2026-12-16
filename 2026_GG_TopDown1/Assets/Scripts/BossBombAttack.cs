using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossBombAttack : MonoBehaviour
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

    [Header("폭격 위치")]
    public Transform[] bombPoints;
    public Vector2 bombSize = new Vector2(6f, 12f);

    [Header("공격 프리팹")]
    public GameObject warningPrefab;
    public GameObject bombPrefab;

    [Header("미사일 설정")]
    public Transform missileFirePoint;
    public GameObject missilePrefab;
    public GameObject explosionPrefab;

    public float missileFlightTime = 0.8f;
    public float missileArcHeight = 4f;
    public float missileScale = 0.5f;
    public float explosionScale = 2f;

    [Header("다중 미사일 설정")]
    [Min(1)]
    public int missilesPerZone = 5;

    [Min(0f)]
    public float missileLaunchInterval = 0.15f;

    public float arcHeightVariation = 1f;

    [Range(0.1f, 1f)]
    public float targetSpread = 0.8f;

    [Header("공격 설정")]
    public int damage = 2;
    public float warningTime = 0.8f;
    public float bombDuration = 0.8f;
    public float bombInterval = 0.2f;

    private bool attacking = false;
    private bool zonePlayerHit = false;
    private int activeMissiles = 0;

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
        if (attacking || !CanAttack())
            yield break;

        if (player == null ||
            playerStats == null ||
            warningPrefab == null ||
            missileFirePoint == null ||
            missilePrefab == null ||
            explosionPrefab == null ||
            bombPoints == null ||
            bombPoints.Length == 0)
        {
            Debug.LogError("폭격 공격 Inspector 연결 확인");
            yield break;
        }

        if (missilePrefab.GetComponent<BossMissile>() == null)
        {
            Debug.LogError("Missile Prefab에 BossMissile 필요");
            yield break;
        }

        if (explosionPrefab.GetComponent<MissileExplosion>() == null)
        {
            Debug.LogError("Explosion Prefab에 MissileExplosion 필요");
            yield break;
        }

        attacking = true;

        ClearEffects();

        if (bossIdle != null)
            bossIdle.enabled = false;

        Debug.Log("다중 미사일 폭격 시작");

        // 보스 준비 애니메이션 1회
        for (int i = 0; i < 3; i++)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            SetFrame(i);

            yield return new WaitForSeconds(frameTime);
        }

        // 발사 자세 유지
        SetFrame(3);

        // 왼쪽 → 중앙 → 오른쪽
        for (int zone = 0; zone < bombPoints.Length; zone++)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            if (bombPoints[zone] == null)
                continue;

            Vector3 zoneCenter = bombPoints[zone].position;

            zonePlayerHit = false;
            activeMissiles = 0;

            Debug.Log((zone + 1) + "차 구역 폭격 시작");

            // 1. 경고 발판 생성
            GameObject warning = SpawnArea(
                warningPrefab,
                zoneCenter,
                new Color(1f, 0.1f, 0.1f, 0.4f),
                5
            );

            float elapsed = 0f;

            while (elapsed < warningTime)
            {
                if (!CanAttack())
                {
                    FinishAttack();
                    yield break;
                }

                elapsed += Time.deltaTime;

                SetFrame(3);

                SpriteRenderer sr =
                    warning.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    float alpha = Mathf.Lerp(
                        0.3f,
                        0.8f,
                        elapsed / Mathf.Max(0.01f, warningTime)
                    );

                    sr.color = new Color(
                        1f, 0.1f, 0.1f, alpha
                    );
                }

                yield return null;
            }

            // 2. 여러 발의 미사일 연속 발사
            int missileCount = Mathf.Max(1, missilesPerZone);

            for (int i = 0; i < missileCount; i++)
            {
                if (!CanAttack())
                {
                    FinishAttack();
                    yield break;
                }

                // 구역 내부의 착탄 위치 계산
                Vector3 target = GetMissileTarget(
                    zoneCenter,
                    i,
                    missileCount
                );

                // 미사일마다 곡선 높이 변경
                float arcHeight = Mathf.Max(
                    0f,
                    missileArcHeight + Random.Range(
                        -arcHeightVariation,
                        arcHeightVariation
                    )
                );

                activeMissiles++;

                // 이전 미사일이 비행 중이어도 다음 미사일 발사
                StartCoroutine(
                    LaunchMissile(
                        target,
                        zoneCenter,
                        arcHeight
                    )
                );

                Debug.Log(
                    "구역 " + (zone + 1) +
                    " / 미사일 " + (i + 1) +
                    " 발사"
                );

                // 미사일 발사 간격
                if (i < missileCount - 1)
                {
                    float launchElapsed = 0f;

                    while (launchElapsed < missileLaunchInterval)
                    {
                        if (!CanAttack())
                        {
                            FinishAttack();
                            yield break;
                        }

                        launchElapsed += Time.deltaTime;

                        SetFrame(3);

                        yield return null;
                    }
                }
            }

            // 3. 모든 미사일의 착탄 대기
            while (activeMissiles > 0)
            {
                if (!CanAttack())
                {
                    FinishAttack();
                    yield break;
                }

                SetFrame(3);

                yield return null;
            }

            RemoveObject(warning);

            // 4. 폭발 애니메이션 종료 대기
            float effectWait = bombDuration;

            MissileExplosion explosionScript =
                explosionPrefab.GetComponent<MissileExplosion>();

            if (explosionScript != null &&
                explosionScript.explosionSprites != null)
            {
                float animationDuration =
                    explosionScript.explosionSprites.Length *
                    Mathf.Max(0.01f, explosionScript.frameTime);

                effectWait = Mathf.Max(
                    bombDuration,
                    animationDuration
                );
            }

            elapsed = 0f;

            while (elapsed < effectWait)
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

            Debug.Log((zone + 1) + "차 구역 폭격 종료");

            // 다음 구역 공격 대기
            if (zone < bombPoints.Length - 1)
            {
                yield return new WaitForSeconds(bombInterval);
            }
        }

        // 보스 공격 종료 애니메이션 1회
        if (CanAttack())
        {
            SetFrame(4);

            yield return new WaitForSeconds(frameTime);
        }

        FinishAttack();

        Debug.Log("다중 미사일 폭격 종료");
    }

    // 개별 미사일 발사 및 착탄
    IEnumerator LaunchMissile(
        Vector3 target,
        Vector3 zoneCenter,
        float arcHeight)
    {
        if (!CanAttack())
        {
            activeMissiles--;
            yield break;
        }

        Vector3 start = missileFirePoint.position;

        GameObject missile = Instantiate(
            missilePrefab,
            start,
            Quaternion.identity
        );

        missile.SetActive(true);

        missile.transform.localScale =
            Vector3.one * missileScale;

        spawnedObjects.Add(missile);

        BossMissile missileScript =
            missile.GetComponent<BossMissile>();

        // 미사일 곡선 비행
        IEnumerator flight = missileScript.Fly(
            start,
            target,
            missileFlightTime,
            arcHeight
        );

        while (CanAttack() && flight.MoveNext())
        {
            yield return flight.Current;
        }

        RemoveObject(missile);

        if (!CanAttack())
        {
            activeMissiles--;
            yield break;
        }

        // 착탄 위치에 폭발 생성
        GameObject explosion = Instantiate(
            explosionPrefab,
            target,
            Quaternion.identity
        );

        explosion.transform.localScale =
            Vector3.one * explosionScale;

        explosion.SetActive(true);

        spawnedObjects.Add(explosion);

        // 구역당 최대 한 번만 피해 적용
        if (!zonePlayerHit && IsPlayerInside(zoneCenter))
        {
            zonePlayerHit = true;

            playerStats.Damage(damage);

            Debug.Log("미사일 폭격 피해: " + damage);
        }

        activeMissiles--;
    }

    // 미사일 착탄 위치 분산
    Vector3 GetMissileTarget(
        Vector3 center,
        int index,
        int count)
    {
        if (count <= 1)
            return center;

        // 첫 번째 미사일은 구역 중앙
        if (index == 0)
            return center;

        // 나머지 미사일은 구역 내부에 분산
        float angle =
            (index - 1) * 360f / (count - 1);

        float radians = angle * Mathf.Deg2Rad;

        float halfWidth =
            bombSize.x * 0.5f * targetSpread;

        float halfHeight =
            bombSize.y * 0.5f * targetSpread;

        float x = Mathf.Cos(radians) * halfWidth;
        float y = Mathf.Sin(radians) * halfHeight;

        return center + new Vector3(x, y, 0f);
    }

    // 플레이어가 폭격 범위 안에 있는지 확인
    bool IsPlayerInside(Vector3 center)
    {
        if (player == null)
            return false;

        Vector3 difference = player.position - center;

        return Mathf.Abs(difference.x) <= bombSize.x / 2f &&
               Mathf.Abs(difference.y) <= bombSize.y / 2f;
    }

    // 경고 발판 생성
    GameObject SpawnArea(
        GameObject prefab,
        Vector3 position,
        Color color,
        int order)
    {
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
            Vector2 size = sr.sprite.bounds.size;

            obj.transform.localScale = new Vector3(
                bombSize.x / Mathf.Max(0.01f, size.x),
                bombSize.y / Mathf.Max(0.01f, size.y),
                1f
            );

            sr.color = color;
            sr.sortingOrder = order;
            sr.enabled = true;
        }

        spawnedObjects.Add(obj);

        return obj;
    }

    // 보스 애니메이션 프레임 변경
    void SetFrame(int index)
    {
        if (bossRenderer == null ||
            attackSprites == null ||
            index < 0 ||
            index >= attackSprites.Length)
            return;

        if (attackSprites[index] != null)
        {
            bossRenderer.sprite = attackSprites[index];
        }
    }

    // 개별 오브젝트 제거
    void RemoveObject(GameObject obj)
    {
        spawnedObjects.Remove(obj);

        if (obj != null)
        {
            obj.SetActive(false);
            Destroy(obj);
        }
    }

    // 생성된 이펙트 전체 제거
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
        StopAllCoroutines();

        ClearEffects();

        activeMissiles = 0;
        zonePlayerHit = false;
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

        activeMissiles = 0;
        zonePlayerHit = false;
        attacking = false;
    }

    // Scene에서 공격 범위 확인
    void OnDrawGizmosSelected()
    {
        if (bombPoints == null)
            return;

        foreach (Transform point in bombPoints)
        {
            if (point == null)
                continue;

            Gizmos.color = Color.red;

            Gizmos.DrawWireCube(
                point.position,
                new Vector3(
                    bombSize.x,
                    bombSize.y,
                    0.1f
                )
            );

            Gizmos.color = Color.yellow;

            int count = Mathf.Max(1, missilesPerZone);

            for (int i = 0; i < count; i++)
            {
                Vector3 target = GetMissileTarget(
                    point.position,
                    i,
                    count
                );

                Gizmos.DrawWireSphere(target, 0.3f);
            }
        }
    }
}