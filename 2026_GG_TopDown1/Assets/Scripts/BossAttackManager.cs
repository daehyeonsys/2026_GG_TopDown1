using UnityEngine;
using System.Collections;

[DisallowMultipleComponent]
public class BossAttackManager : MonoBehaviour
{
    public enum TestPattern
    {
        All, Power, Laser, Bomb, Annihilation
    }

    [Header("보스 등장 시스템")]
    public BossIntro bossIntro;
    public Damageable bossHealth;
    public DialogueBox dialogueBox;

    [Header("공격 테스트")]
    public bool testMode = false;
    public float testDelay = 2f;
    public TestPattern testPattern = TestPattern.All;

    [Header("공격 패턴")]
    public BossPowerAttack powerAttack;
    public BossLaserAttack laserAttack;
    public BossBombAttack bombAttack;
    public BossAnnihilationAttack annihilationAttack;

    [Header("공격 간격")]
    public float firstAttackDelay = 2f;
    public float attackInterval = 2f;

    [Header("현재 공격 상태")]
    [SerializeField] private bool battleStarted;
    [SerializeField] private bool isAttacking;
    [SerializeField] private string currentAttack = "대기";

    private bool battleEnded;
    private Coroutine attackRoutine;
    private static BossAttackManager activeManager;

    void Awake()
    {
        if (activeManager != null && activeManager != this)
        {
            enabled = false;
            return;
        }

        activeManager = this;
        battleStarted = false;
        battleEnded = false;
        isAttacking = false;

        FindReferences();
    }

    // 대화 종료 후 자동 전투 시작
    IEnumerator Start()
    {
        FindReferences();

        if (bossIntro == null || bossHealth == null)
        {
            Debug.LogError("Boss Intro 또는 Boss Health 연결 확인");
            yield break;
        }

        if (battleStarted)
            yield break;

        currentAttack = "보스 등장 연출 대기";

        while (!battleStarted && !battleEnded)
        {
            if (bossHealth == null || bossHealth.IsDead)
                yield break;

            if (ReadyToStart())
            {
                BeginBattle();
                yield break;
            }

            yield return null;
        }
    }

    void FindReferences()
    {
        if (bossIntro == null)
            bossIntro = GetComponent<BossIntro>();

        if (bossIntro == null)
            bossIntro = FindFirstObjectByType<BossIntro>();

        if (bossIntro != null)
        {
            if (bossHealth == null && bossIntro.boss != null)
                bossHealth = bossIntro.boss.GetComponent<Damageable>();

            if (dialogueBox == null)
                dialogueBox = bossIntro.dialogueBox;
        }

        powerAttack = FindAttack(powerAttack);
        laserAttack = FindAttack(laserAttack);
        bombAttack = FindAttack(bombAttack);
        annihilationAttack = FindAttack(annihilationAttack);
    }

    T FindAttack<T>(T component) where T : MonoBehaviour
    {
        if (component != null)
            return component;

        component = GetComponentInChildren<T>(true);

        if (component == null &&
            bossIntro != null &&
            bossIntro.boss != null)
        {
            component =
                bossIntro.boss.GetComponentInChildren<T>(true);
        }

        return component;
    }

    bool ReadyToStart()
    {
        return bossIntro != null &&
               bossIntro.introFinished &&
               bossHealth != null &&
               !bossHealth.IsDead &&
               GameData.hp > 0 &&
               (dialogueBox == null || !dialogueBox.isOpen);
    }

    // 기존 BossIntro 호출 방식도 유지
    public void BeginBattle()
    {
        if (activeManager != this ||
            !isActiveAndEnabled ||
            battleStarted ||
            battleEnded ||
            attackRoutine != null)
            return;

        FindReferences();

        if (!ReadyToStart())
            return;

        battleStarted = true;
        currentAttack = "첫 공격 준비";

        Debug.Log("보스 전투 시작");

        attackRoutine = StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0f, testMode ? testDelay : firstAttackDelay));

        while (CanAttack())
        {
            // 1. 바닥 전력 방출
            if (ShouldAttack(TestPattern.Power))
            {
                yield return RunAttack(
                    powerAttack != null
                        ? powerAttack.PowerAttack() : null,
                    "바닥 전력 방출");
            }

            // 2. 레이저 공격
            if (ShouldAttack(TestPattern.Laser))
            {
                yield return RunAttack(
                    laserAttack != null
                        ? laserAttack.Attack() : null,
                    "방어 시스템 레이저");
            }

            // 3. 미사일 폭격
            if (ShouldAttack(TestPattern.Bomb))
            {
                yield return RunAttack(
                    bombAttack != null
                        ? bombAttack.Attack() : null,
                    "순차 구역 폭격");
            }

            // 4. 구역 섬멸
            if (ShouldAttack(TestPattern.Annihilation))
            {
                yield return RunAttack(
                    annihilationAttack != null
                        ? annihilationAttack.Attack() : null,
                    "구역 섬멸 프로토콜");
            }

            yield return null;
        }

        battleStarted = false;
        isAttacking = false;
        currentAttack = "전투 종료";
        attackRoutine = null;
    }

    // 공격 실행 및 대기
    IEnumerator RunAttack(IEnumerator attack, string attackName)
    {
        if (!CanAttack() || isAttacking)
            yield break;

        while (dialogueBox != null && dialogueBox.isOpen)
        {
            if (!CanAttack())
                yield break;

            yield return null;
        }

        if (!CanAttack())
            yield break;

        if (attack == null)
        {
            Debug.LogError(attackName + " 연결 확인");
        }
        else
        {
            isAttacking = true;
            currentAttack = attackName;

            Debug.Log("공격 시작 : " + attackName);

            yield return attack;

            isAttacking = false;
        }

        if (CanAttack())
        {
            currentAttack = "다음 공격 대기";

            yield return new WaitForSeconds(
                Mathf.Max(0f, attackInterval));
        }
    }

    bool ShouldAttack(TestPattern pattern)
    {
        return CanAttack() &&
               (!testMode ||
                testPattern == TestPattern.All ||
                testPattern == pattern);
    }

    bool CanAttack()
    {
        return battleStarted &&
               !battleEnded &&
               bossIntro != null &&
               bossIntro.introFinished &&
               bossHealth != null &&
               !bossHealth.IsDead &&
               GameData.hp > 0;
    }

    // 보스 사망 시 공격 중단
    public void EndBattle()
    {
        battleEnded = true;

        StopAttackLoop();

        if (powerAttack != null)
            powerAttack.enabled = false;

        if (laserAttack != null)
            laserAttack.enabled = false;

        if (bombAttack != null)
            bombAttack.enabled = false;

        if (annihilationAttack != null)
            annihilationAttack.enabled = false;

        currentAttack = "전투 종료";
    }

    void StopAttackLoop()
    {
        StopAllCoroutines();

        attackRoutine = null;
        battleStarted = false;
        isAttacking = false;
    }

    void OnDisable()
    {
        StopAttackLoop();
        currentAttack = "비활성화";
    }

    void OnDestroy()
    {
        if (activeManager == this)
            activeManager = null;
    }
}