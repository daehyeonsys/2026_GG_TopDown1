using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossPowerAttack : MonoBehaviour
{
    [Header("보스 등장")]
    public BossIntro bossIntro;

    [Header("보스 체력")]
    public Damageable bossHealth;

    [Header("보스 애니메이션")]
    public BossIdle bossIdle;
    public SpriteRenderer bossRenderer;
    public Sprite[] attackSprites;
    public float frameTime = 0.2f;

    [Header("플레이어")]
    public Transform player;
    public PlayerStats playerStats;

    [Header("공격 위치")]
    public Transform[] attackPoints;
    public Vector2 attackSize = new Vector2(4.5f, 4.5f);
    public int attackCount = 4;

    [Header("공격 프리팹")]
    public GameObject warningPrefab;
    public GameObject electricEffectPrefab;

    [Header("공격 설정")]
    public int damage = 2;
    public float warningTime = 1.8f;
    public float attackDuration = 0.5f;

    private bool attacking;

    private List<GameObject> spawnedObjects =
        new List<GameObject>();

    bool CanAttack()
    {
        return bossIntro != null &&
               bossIntro.introFinished &&
               bossHealth != null &&
               !bossHealth.IsDead &&
               GameData.hp > 0;
    }

    public IEnumerator PowerAttack()
    {
        if (attacking || !CanAttack())
            yield break;

        if (player == null ||
            playerStats == null ||
            warningPrefab == null ||
            electricEffectPrefab == null ||
            attackPoints == null)
        {
            Debug.LogError("[전력 방출] Inspector 연결 확인");
            yield break;
        }

        PowerEffect effectScript =
            electricEffectPrefab.GetComponent<PowerEffect>();

        if (effectScript == null ||
            effectScript.effectSprites == null ||
            effectScript.effectSprites.Length == 0)
        {
            Debug.LogError("[전력 방출] 이펙트 설정 확인");
            yield break;
        }

        List<Transform> availablePoints =
            new List<Transform>();

        foreach (Transform point in attackPoints)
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

        Debug.Log("[전력 방출] 공격 시작");

        List<Vector3> selectedPoints =
            new List<Vector3>();

        List<GameObject> warnings =
            new List<GameObject>();

        int count = Mathf.Clamp(
            attackCount, 1, availablePoints.Count
        );

        // 중복되지 않는 무작위 공격 위치 선정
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
                new Color(1f, 0.1f, 0.1f, 0.35f),
                5
            );

            warnings.Add(warning);
        }

        // 경고 및 보스 준비 애니메이션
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

        // 경고 제거
        foreach (GameObject warning in warnings)
        {
            RemoveObject(warning);
        }

        SetFrame(3);

        // 전력 방출 애니메이션 생성
        foreach (Vector3 position in selectedPoints)
        {
            SpawnEffect(
                electricEffectPrefab,
                position,
                attackSize,
                Color.white,
                6
            );
        }

        // 피해 판정은 한 번만 적용
        foreach (Vector3 position in selectedPoints)
        {
            Vector3 difference =
                player.position - position;

            if (Mathf.Abs(difference.x) <= attackSize.x / 2f &&
                Mathf.Abs(difference.y) <= attackSize.y / 2f)
            {
                playerStats.Damage(damage);
                break;
            }
        }

        // 이펙트 재생 완료 대기
        float effectDuration =
            effectScript.effectSprites.Length *
            Mathf.Max(0.01f, effectScript.frameTime);

        float duration = Mathf.Max(
            attackDuration, effectDuration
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
            yield return null;
        }

        SetFrame(0);

        FinishAttack();

        Debug.Log("[전력 방출] 공격 종료");
    }

    GameObject SpawnEffect(
        GameObject prefab,
        Vector3 position,
        Vector2 size,
        Color color,
        int order)
    {
        GameObject obj = Instantiate(
            prefab, position, Quaternion.identity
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
        if (attackPoints == null)
            return;

        Gizmos.color = Color.red;

        foreach (Transform point in attackPoints)
        {
            if (point != null)
            {
                Gizmos.DrawWireCube(
                    point.position,
                    new Vector3(
                        attackSize.x,
                        attackSize.y,
                        0.1f
                    )
                );
            }
        }
    }
}