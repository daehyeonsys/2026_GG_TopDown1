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

    [Header("레이저 공격 위치")]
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
        if (!CanAttack())
            yield break;

        if (warningPrefab == null ||
            laserPrefab == null ||
            player == null ||
            playerStats == null)
        {
            Debug.LogError("레이저 공격 Inspector 연결 확인");
            yield break;
        }

        // 가로 또는 세로 공격 선택
        bool horizontal = Random.value > 0.5f;

        Transform[] points = horizontal
            ? horizontalPoints
            : verticalPoints;

        if (points == null || points.Length == 0)
            yield break;

        Vector2 size = horizontal
            ? new Vector2(horizontalLength, laserWidth)
            : new Vector2(laserWidth, verticalLength);

        List<Transform> available =
            new List<Transform>();

        foreach (Transform point in points)
        {
            if (point != null)
                available.Add(point);
        }

        List<Vector3> selected =
            new List<Vector3>();

        int count = Mathf.Clamp(
            attackCount, 0, available.Count);

        if (count == 0)
            yield break;

        // 대기 애니메이션 중지
        if (bossIdle != null)
            bossIdle.enabled = false;

        // 무작위 공격 위치 선택
        for (int i = 0; i < count; i++)
        {
            int randomIndex =
                Random.Range(0, available.Count);

            selected.Add(
                available[randomIndex].position);

            available.RemoveAt(randomIndex);
        }

        // 빨간색 경고 발판 생성
        foreach (Vector3 position in selected)
        {
            SpawnEffect(
                warningPrefab,
                position,
                size,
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

            // 경고 발판 점멸
            float alpha = Mathf.Lerp(
                0.3f, 0.75f,
                Mathf.PingPong(elapsed * 4f, 1f));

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

        // 레이저 발사 애니메이션
        SetFrame(3);

        foreach (Vector3 position in selected)
        {
            SpawnEffect(
                laserPrefab,
                position,
                size,
                new Color(1f, 0.25f, 0.2f, 1f),
                6);
        }

        Debug.Log("방어 시스템 레이저 발사!");

        bool playerHit = false;
        elapsed = 0f;

        // 레이저 피해 판정
        while (elapsed < attackDuration)
        {
            if (!CanAttack())
                break;

            elapsed += Time.deltaTime;

            if (!playerHit)
            {
                foreach (Vector3 position in selected)
                {
                    Vector3 difference =
                        player.position - position;

                    if (Mathf.Abs(difference.x)
                            <= size.x / 2f &&
                        Mathf.Abs(difference.y)
                            <= size.y / 2f)
                    {
                        playerStats.Damage(damage);

                        playerHit = true;
                        break;
                    }
                }
            }

            yield return null;
        }

        // 레이저 제거
        ClearEffects();

        // 공격 종료 애니메이션
        if (CanAttack())
        {
            SetFrame(4);

            yield return new WaitForSeconds(frameTime);
        }

        FinishAttack();
    }

    // 경고 발판 및 레이저 생성
    void SpawnEffect(
        GameObject prefab,
        Vector3 position,
        Vector2 size,
        Color color,
        int order)
    {
        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.identity);

        obj.SetActive(true);

        SpriteRenderer sr =
            obj.GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            Vector2 spriteSize =
                sr.sprite.bounds.size;

            obj.transform.localScale = new Vector3(
                size.x / Mathf.Max(0.01f, spriteSize.x),
                size.y / Mathf.Max(0.01f, spriteSize.y),
                1f);

            sr.color = color;
            sr.sortingOrder = order;
        }

        spawnedObjects.Add(obj);
    }

    // 공격 스프라이트 변경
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

    // 공격 효과 제거
    void ClearEffects()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedObjects.Clear();
    }

    // 기본 대기 상태로 복귀
    void FinishAttack()
    {
        ClearEffects();

        if (bossIdle != null && CanAttack())
            bossIdle.enabled = true;
    }

    void OnDisable()
    {
        ClearEffects();
    }
}