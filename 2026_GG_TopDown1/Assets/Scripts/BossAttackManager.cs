using UnityEngine;
using System.Collections;

public class BossAttackManager : MonoBehaviour
{
    public enum TestPattern
    {
        All,
        Power,
        Laser,
        Bomb,
        Annihilation
    }

    [Header("보스 등장 시스템")]
    public BossIntro bossIntro;
    public Damageable bossHealth;
    public DialogueBox dialogueBox;

    [Header("공격 테스트")]
    public bool testMode = false;
    public float testDelay = 5f;
    public TestPattern testPattern = TestPattern.All;

    [Header("공격 패턴")]
    public BossPowerAttack powerAttack;
    public BossLaserAttack laserAttack;
    public BossBombAttack bombAttack;
    public BossAnnihilationAttack annihilationAttack;

    [Header("공격 간격")]
    public float firstAttackDelay = 3f;
    public float attackInterval = 3f;

    IEnumerator Start()
    {
        Debug.Log("보스 공격 관리자 실행");

        if (bossIntro == null || bossHealth == null)
        {
            Debug.LogError("보스 등장 시스템 연결 확인");
            yield break;
        }

        // 공격 컴포넌트 자동 연결
        if (powerAttack == null)
            powerAttack = GetComponent<BossPowerAttack>();

        if (laserAttack == null)
            laserAttack = GetComponent<BossLaserAttack>();

        if (bombAttack == null)
            bombAttack = GetComponent<BossBombAttack>();

        if (annihilationAttack == null)
            annihilationAttack =
                GetComponent<BossAnnihilationAttack>();

        // 테스트 모드
        if (testMode)
        {
            Debug.Log("보스 공격 테스트 모드");

            yield return new WaitForSecondsRealtime(
                testDelay);

            bossIntro.introFinished = true;
        }
        else
        {
            // 보스 등장 연출 종료 대기
            yield return new WaitUntil(
                () => bossIntro.introFinished);

            // 대화 종료 대기
            yield return new WaitUntil(
                () => dialogueBox == null ||
                      !dialogueBox.isOpen);

            yield return new WaitForSeconds(
                firstAttackDelay);
        }

        Debug.Log("보스 공격 시스템 시작");

        while (CanAttack())
        {
            // ============================
            // 패턴 1: 바닥 전력 방출
            // ============================

            if (ShouldAttack(TestPattern.Power))
            {
                if (powerAttack != null)
                {
                    Debug.Log("패턴 1: 바닥 전력 방출");

                    yield return StartCoroutine(
                        powerAttack.PowerAttack());
                }
                else
                {
                    Debug.LogError("Power Attack 연결 필요");
                }

                if (!CanAttack())
                    yield break;

                yield return new WaitForSeconds(
                    attackInterval);
            }

            if (!CanAttack())
                yield break;

            // ============================
            // 패턴 2: 방어 시스템 레이저
            // ============================

            if (ShouldAttack(TestPattern.Laser))
            {
                if (laserAttack != null)
                {
                    Debug.Log("패턴 2: 방어 시스템 레이저");

                    yield return StartCoroutine(
                        laserAttack.Attack());
                }
                else
                {
                    Debug.LogError("Laser Attack 연결 필요");
                }

                if (!CanAttack())
                    yield break;

                yield return new WaitForSeconds(
                    attackInterval);
            }

            if (!CanAttack())
                yield break;

            // ============================
            // 패턴 3: 순차 구역 폭격
            // ============================

            if (ShouldAttack(TestPattern.Bomb))
            {
                if (bombAttack != null)
                {
                    Debug.Log("패턴 3: 순차 구역 폭격");

                    yield return StartCoroutine(
                        bombAttack.Attack());
                }
                else
                {
                    Debug.LogError("Bomb Attack 연결 필요");
                }

                if (!CanAttack())
                    yield break;

                yield return new WaitForSeconds(
                    attackInterval);
            }

            if (!CanAttack())
                yield break;

            // ============================
            // 패턴 4: 구역 섬멸 프로토콜
            // ============================

            if (ShouldAttack(TestPattern.Annihilation))
            {
                if (annihilationAttack != null)
                {
                    Debug.Log("패턴 4: 구역 섬멸 프로토콜");

                    yield return StartCoroutine(
                        annihilationAttack.Attack());
                }
                else
                {
                    Debug.LogError(
                        "Annihilation Attack 연결 필요");
                }

                if (!CanAttack())
                    yield break;

                yield return new WaitForSeconds(
                    attackInterval);
            }

            yield return null;
        }
    }

    // 테스트할 공격 선택
    bool ShouldAttack(TestPattern pattern)
    {
        return !testMode ||
               testPattern == TestPattern.All ||
               testPattern == pattern;
    }

    // 공격 가능 상태 확인
    bool CanAttack()
    {
        return GameData.hp > 0 &&
               bossHealth != null &&
               !bossHealth.IsDead;
    }
}