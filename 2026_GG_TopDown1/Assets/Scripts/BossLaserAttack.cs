using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossLaserAttack : MonoBehaviour
{
    [Header("보스 애니메이션")]
    public BossIdle bossIdle;
    public SpriteRenderer bossRenderer;
    public Sprite[] attackSprites;
    public float frameTime = 0.2f;

    [Header("플레이어")]
    public Transform player;
    public PlayerStats playerStats;

    [Header("보스 체력")]
    public Damageable bossHealth;

    [Header("레이저 위치")]
    public Transform[] horizontalPoints;
    public Transform[] verticalPoints;

    [Header("공격 프리팹")]
    public GameObject warningPrefab;
    public GameObject laserPrefab;

    [Header("레이저 범위")]
    public float horizontalLength = 20f;
    public float verticalLength = 12f;
    public float laserWidth = 2f;
    public int attackCount = 2;

    [Header("공격 설정")]
    public float warningTime = 1.8f;
    public float attackDuration = 0.6f;
    public int damage = 2;

    [Header("레이저 이펙트 설정")]
    [Range(0.1f, 1f)]
    public float minimumAlpha = 0.75f;

    public float pulseSpeed = 20f;

    private bool attacking;

    private List<GameObject> spawnedObjects =
        new List<GameObject>();

    bool CanAttack()
    {
        return bossHealth != null &&
               !bossHealth.IsDead &&
               GameData.hp > 0;
    }

    public IEnumerator Attack()
    {
        if (attacking || !CanAttack())
            yield break;

        if (player == null ||
            playerStats == null ||
            warningPrefab == null ||
            laserPrefab == null)
        {
            Debug.LogError("[레이저] Inspector 연결 확인");
            yield break;
        }

        // 가로 또는 세로 방향 무작위 선택
        bool horizontal = Random.value > 0.5f;

        Transform[] sourcePoints = horizontal
            ? horizontalPoints
            : verticalPoints;

        if (sourcePoints == null ||
            sourcePoints.Length == 0)
        {
            Debug.LogError("[레이저] 공격 위치 연결 확인");
            yield break;
        }

        List<Transform> availablePoints =
            new List<Transform>();

        foreach (Transform point in sourcePoints)
        {
            if (point != null &&
                !availablePoints.Contains(point))
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0)
            yield break;

        attacking = true;

        ClearEffects();

        if (bossIdle != null)
            bossIdle.enabled = false;

        Debug.Log(
            horizontal
                ? "[레이저] 가로 공격 시작"
                : "[레이저] 세로 공격 시작"
        );

        float length = horizontal
            ? horizontalLength
            : verticalLength;

        Vector2 attackSize = horizontal
            ? new Vector2(length, laserWidth)
            : new Vector2(laserWidth, length);

        List<Vector3> selectedPoints =
            new List<Vector3>();

        List<GameObject> warnings =
            new List<GameObject>();

        List<GameObject> lasers =
            new List<GameObject>();

        int count = Mathf.Clamp(
            attackCount, 1, availablePoints.Count
        );

        // 중복되지 않는 공격 위치 선택
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(
                0, availablePoints.Count
            );

            Vector3 position =
                availablePoints[index].position;

            selectedPoints.Add(position);
            availablePoints.RemoveAt(index);

            GameObject warning = SpawnEffect(
                warningPrefab,
                position,
                attackSize,
                0f,
                new Color(1f, 0.1f, 0.1f, 0.35f),
                5
            );

            warnings.Add(warning);
        }

        // 경고 애니메이션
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

            SetFrame(
                Mathf.Min(2, Mathf.FloorToInt(progress * 3f))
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
                        1f, 0.1f, 0.1f,
                        Mathf.Lerp(0.3f, 0.8f, progress)
                    );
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
        foreach (GameObject warning in warnings)
        {
            RemoveObject(warning);
        }

        // 보스 발사 자세
        SetFrame(3);

        // 실제 레이저 생성
        foreach (Vector3 position in selectedPoints)
        {
            GameObject laser = SpawnEffect(
                laserPrefab,
                position,
                new Vector2(length, laserWidth),
                horizontal ? 0f : 90f,
                Color.white,
                6
            );

            lasers.Add(laser);
        }

        // 레이저 유지 및 피해 판정
        bool playerHit = false;

        elapsed = 0f;

        while (elapsed < attackDuration)
        {
            if (!CanAttack())
            {
                FinishAttack();
                yield break;
            }

            elapsed += Time.deltaTime;

            float pulse =
                (Mathf.Sin(elapsed * pulseSpeed) + 1f) / 2f;

            float alpha = Mathf.Lerp(
                minimumAlpha, 1f, pulse
            );

            // 레이저 밝기 변화
            foreach (GameObject laser in lasers)
            {
                if (laser == null)
                    continue;

                SpriteRenderer sr =
                    laser.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.color = new Color(
                        1f, 1f, 1f, alpha
                    );
                }
            }

            // 레이저 공격 중 피해는 한 번만
            if (!playerHit)
            {
                foreach (Vector3 position in selectedPoints)
                {
                    Vector3 difference =
                        player.position - position;

                    if (Mathf.Abs(difference.x) <=
                            attackSize.x / 2f &&
                        Mathf.Abs(difference.y) <=
                            attackSize.y / 2f)
                    {
                        playerHit = true;
                        playerStats.Damage(damage);
                        break;
                    }
                }
            }

            yield return null;
        }

        // 레이저 제거
        ClearEffects();

        if (CanAttack())
        {
            SetFrame(4);

            yield return new WaitForSeconds(frameTime);
        }

        FinishAttack();

        Debug.Log("[레이저] 공격 종료");
    }

    GameObject SpawnEffect(
        GameObject prefab,
        Vector3 position,
        Vector2 size,
        float rotation,
        Color color,
        int order)
    {
        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.Euler(0f, 0f, rotation)
        );

        obj.SetActive(true);

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            Vector2 bounds = sr.sprite.bounds.size;

            obj.transform.localScale = new Vector3(
                size.x / Mathf.Max(0.01f, bounds.x),
                size.y / Mathf.Max(0.01f, bounds.y),
                1f
            );

            sr.color = color;
            sr.sortingOrder = order;
            sr.enabled = true;
        }

        spawnedObjects.Add(obj);

        return obj;
    }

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

    void RemoveObject(GameObject obj)
    {
        spawnedObjects.Remove(obj);

        if (obj != null)
        {
            obj.SetActive(false);
            Destroy(obj);
        }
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
        Gizmos.color = Color.red;

        if (horizontalPoints != null)
        {
            foreach (Transform point in horizontalPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireCube(
                        point.position,
                        new Vector3(
                            horizontalLength,
                            laserWidth,
                            0.1f
                        )
                    );
                }
            }
        }

        if (verticalPoints != null)
        {
            foreach (Transform point in verticalPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireCube(
                        point.position,
                        new Vector3(
                            laserWidth,
                            verticalLength,
                            0.1f
                        )
                    );
                }
            }
        }
    }
}