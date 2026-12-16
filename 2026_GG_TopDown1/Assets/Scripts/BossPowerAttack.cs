using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossPowerAttack : MonoBehaviour
{
    [Header("보스 등장 시스템")]
    public BossIntro bossIntro;
    public Damageable bossHealth;

    [Header("보스 애니메이션")]
    public BossIdle bossIdle;
    public SpriteRenderer bossRenderer;
    public Sprite[] attackSprites;
    public float frameTime = 0.2f;

    [Header("플레이어")]
    public Transform player;
    public PlayerStats playerStats;

    [Header("공격 범위")]
    public Transform[] attackPoints;
    public GameObject warningPrefab;
    public Vector2 attackSize = new Vector2(3f, 3f);
    public int attackCount = 4;

    [Header("공격 설정")]
    public int damage = 2;
    public float warningTime = 1.5f;
    public float attackDuration = 0.5f;

    [Header("전기 효과")]
    public GameObject electricEffectPrefab;

    private bool attacking = false;

    private List<GameObject> warnings =
        new List<GameObject>();

    private List<GameObject> effects =
        new List<GameObject>();

    bool CanAttack()
    {
        if (bossIntro == null ||
            !bossIntro.introFinished)
            return false;

        if (bossHealth != null && bossHealth.IsDead)
            return false;

        if (GameData.hp <= 0)
            return false;

        return true;
    }

    // BossAttackManager에서 실행
    public IEnumerator PowerAttack()
    {
        if (attacking || !CanAttack())
            yield break;

        // Inspector 연결 확인
        if (warningPrefab == null)
        {
            Debug.LogError("Warning Prefab 연결 필요");
            yield break;
        }

        if (attackPoints == null ||
            attackPoints.Length == 0)
        {
            Debug.LogError("Attack Points 연결 필요");
            yield break;
        }

        if (player == null || playerStats == null)
        {
            Debug.LogError("Player 연결 필요");
            yield break;
        }

        List<Transform> available =
            new List<Transform>();

        foreach (Transform point in attackPoints)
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

        attacking = true;

        Debug.Log("바닥 전력 방출 공격 시작");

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
            GameObject warning = Instantiate(
                warningPrefab,
                position,
                Quaternion.identity);

            warning.SetActive(true);

            warning.transform.localScale =
                new Vector3(
                    attackSize.x,
                    attackSize.y,
                    1f);

            SpriteRenderer sr =
                warning.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                sr.enabled = true;
                sr.sortingOrder = 5;

                sr.color = new Color(
                    1f, 0.1f, 0.1f, 0.45f);
            }

            warnings.Add(warning);
        }

        Debug.Log("경고 발판 생성: " + warnings.Count);

        // 공격 준비 및 경고 표시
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
                elapsed / Mathf.Max(0.01f, warningTime));

            // 공격 준비 애니메이션
            if (progress < 0.33f)
                SetFrame(0);
            else if (progress < 0.66f)
                SetFrame(1);
            else
                SetFrame(2);

            float alpha = Mathf.Lerp(
                0.3f, 0.75f, progress);

            foreach (GameObject warning in warnings)
            {
                if (warning == null)
                    continue;

                SpriteRenderer sr =
                    warning.GetComponent<SpriteRenderer>();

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

        // 마지막 공격 프레임
        SetFrame(3);

        Debug.Log("전력 방출!");

        bool playerHit = false;

        foreach (Vector3 position in selected)
        {
            // 전기 효과 생성
            if (electricEffectPrefab != null)
            {
                GameObject effect = Instantiate(
                    electricEffectPrefab,
                    position,
                    Quaternion.identity);

                effect.SetActive(true);

                effects.Add(effect);
            }

            // 공격 범위 판정
            Vector3 difference =
                player.position - position;

            if (Mathf.Abs(difference.x)
                    <= attackSize.x / 2f &&
                Mathf.Abs(difference.y)
                    <= attackSize.y / 2f)
            {
                playerHit = true;
            }
        }

        // 피해는 공격당 한 번만 적용
        if (playerHit)
        {
            playerStats.Damage(damage);

            Debug.Log("플레이어 피해: " + damage);
        }

        // 공격 발동 시 발판 색상 변경
        foreach (GameObject warning in warnings)
        {
            if (warning == null)
                continue;

            SpriteRenderer sr =
                warning.GetComponent<SpriteRenderer>();

            if (sr != null)
            {
                sr.color = new Color(
                    1f, 0.35f, 0.1f, 0.8f);
            }
        }

        // 공격 효과 유지
        yield return new WaitForSecondsRealtime(
            attackDuration);

        ClearAttack();

        if (!CanAttack())
        {
            FinishAttack();
            yield break;
        }

        // 기본 자세 복귀
        SetFrame(0);

        yield return new WaitForSecondsRealtime(
            frameTime);

        FinishAttack();

        Debug.Log("바닥 전력 방출 공격 종료");
    }

    // 공격 애니메이션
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
    void ClearAttack()
    {
        foreach (GameObject warning in warnings)
        {
            if (warning != null)
                Destroy(warning);
        }

        foreach (GameObject effect in effects)
        {
            if (effect != null)
                Destroy(effect);
        }

        warnings.Clear();
        effects.Clear();
    }

    // 공격 종료 및 대기 상태 복귀
    void FinishAttack()
    {
        ClearAttack();

        attacking = false;

        if (bossIdle != null &&
            (bossHealth == null || !bossHealth.IsDead))
        {
            bossIdle.enabled = true;
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        FinishAttack();
    }
}