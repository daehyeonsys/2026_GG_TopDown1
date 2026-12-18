using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(TopDownPlayerFixed))]
[RequireComponent(typeof(WeaponSystem))]
[RequireComponent(typeof(PlayerAttackAnimation))]
public class PlayerCombat : MonoBehaviour
{
    [Header("기존 시스템")]
    public TopDownPlayerFixed playerMovement;
    public WeaponSystem weaponSystem;
    public DialogueBox dialogueBox;

    [Header("공격 애니메이션")]
    public PlayerAttackAnimation attackAnimation;

    [Header("공격 제한")]
    public GameObject terminalPanel;

    [Header("적 레이어")]
    public LayerMask enemyLayer;

    [Header("쇠파이프 공격 설정")]
    public int pipeBonusDamage = 1;
    public float pipeRange = 1.2f;
    public float pipeAngle = 90f;
    public float pipeCooldown = 0.5f;
    public float pipeWindup = 0.1f;
    public float pipeRecovery = 0.2f;
    public float pipeHitFrameTime = 0.12f;

    [Header("근접 공격 판정 보정")]
    public float pipeRangePadding = 0.15f;

    [Range(3, 31)]
    public int pipeCheckCount = 15;

    public bool showPipeDebug = false;

    [Header("권총 공격 설정")]
    public Bullet bulletPrefab;
    public LayerMask bulletHitLayers;
    public int pistolBonusDamage = 0;
    public float pistolCooldown = 0.35f;
    public float pistolWindup = 0.05f;
    public float pistolRecovery = 0.15f;
    public float pistolFireFrameTime = 0.08f;
    public float fireOffset = 0.35f;

    private float nextAttackTime;
    private bool isAttacking;

    void Awake()
    {
        if (playerMovement == null)
        {
            playerMovement =
                GetComponent<TopDownPlayerFixed>();
        }

        if (weaponSystem == null)
        {
            weaponSystem =
                GetComponent<WeaponSystem>();
        }

        if (attackAnimation == null)
        {
            attackAnimation =
                GetComponent<PlayerAttackAnimation>();
        }

        if (dialogueBox == null)
        {
            dialogueBox =
                playerMovement.dialogueBox;
        }
    }

    void Update()
    {
        if (isAttacking)
        {
            if (IsCombatBlocked())
            {
                StopAllCoroutines();
                EndAttack();
            }

            return;
        }

        if (IsCombatBlocked() ||
            Time.time < nextAttackTime)
        {
            return;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    bool IsCombatBlocked()
    {
        return Time.timeScale <= 0f ||
               GameData.hp <= 0 ||
               !playerMovement.isActiveAndEnabled ||
               (dialogueBox != null &&
                dialogueBox.isOpen) ||
               (terminalPanel != null &&
                terminalPanel.activeInHierarchy);
    }

    void TryAttack()
    {
        int weapon = weaponSystem.equippedWeapon;

        if (weapon == 3 && weaponSystem.hasPipe)
        {
            StartCoroutine(Attack(3));
        }
        else if (weapon == 4 &&
                 weaponSystem.hasPistol)
        {
            if (bulletPrefab == null)
            {
                Debug.LogError(
                    "Bullet Prefab이 연결되지 않았습니다."
                );

                return;
            }

            StartCoroutine(Attack(4));
        }
    }

    // ==============================
    // 공통 공격 및 애니메이션
    // ==============================

    IEnumerator Attack(int weapon)
    {
        bool isPipe = weapon == 3;

        float cooldown =
            isPipe ? pipeCooldown : pistolCooldown;

        float windup =
            isPipe ? pipeWindup : pistolWindup;

        float recovery =
            isPipe ? pipeRecovery : pistolRecovery;

        float hitTime =
            isPipe
            ? pipeHitFrameTime
            : pistolFireFrameTime;

        isAttacking = true;

        playerMovement.SetAttacking(true);

        nextAttackTime = Time.time + cooldown;

        int direction =
            playerMovement.FacingDirection;

        Vector2 attackDirection =
            playerMovement.FacingVector;

        ShowFrame(weapon, direction, 0);

        yield return new WaitForSeconds(
            Mathf.Max(0.01f, windup)
        );

        if (IsCombatBlocked() ||
            weaponSystem.equippedWeapon != weapon)
        {
            EndAttack();
            yield break;
        }

        ShowFrame(weapon, direction, 1);

        if (isPipe)
        {
            PerformPipeHit(attackDirection);
        }
        else
        {
            FireBullet(attackDirection);

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.PistolShake();
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0.01f, hitTime)
        );

        ShowFrame(weapon, direction, 2);

        yield return new WaitForSeconds(
            Mathf.Max(0.01f, recovery - hitTime)
        );

        EndAttack();
    }

    void ShowFrame(
        int weapon,
        int direction,
        int frame)
    {
        if (attackAnimation != null)
        {
            attackAnimation.ShowFrame(
                weapon, direction, frame
            );
        }
    }

    void EndAttack()
    {
        isAttacking = false;

        if (playerMovement != null)
        {
            playerMovement.SetAttacking(false);
        }
    }

    // ==============================
    // 개선된 쇠파이프 공격
    // ==============================

    void PerformPipeHit(Vector2 attackDirection)
    {
        Vector2 origin = transform.position;

        if (attackDirection.sqrMagnitude < 0.0001f)
        {
            attackDirection = Vector2.down;
        }

        attackDirection.Normalize();

        float actualRange = Mathf.Max(
            0.01f,
            pipeRange + pipeRangePadding
        );

        // 근접 공격 범위 내 Collider 탐색
        Collider2D[] targets =
            Physics2D.OverlapCircleAll(
                origin,
                actualRange,
                enemyLayer
            );

        HashSet<Damageable> damagedEnemies =
            new HashSet<Damageable>();

        int damage = Mathf.Max(
            1,
            GameData.attack + pipeBonusDamage
        );

        bool hitSuccess = false;

        if (showPipeDebug)
        {
            Debug.Log(
                "[쇠파이프] 감지된 Collider 수: " +
                targets.Length
            );
        }

        foreach (Collider2D target in targets)
        {
            if (target == null)
                continue;

            // 기존 Trigger 제외 조건 유지
            if (target.isTrigger)
                continue;

            Damageable enemy =
                target.GetComponentInParent<Damageable>();

            if (enemy == null || enemy.IsDead)
                continue;

            if (damagedEnemies.Contains(enemy))
                continue;

            // 대형 보스 대응 공격 판정
            bool insideAttack = IsInsidePipeAttack(
                target,
                origin,
                attackDirection,
                actualRange
            );

            if (!insideAttack)
            {
                if (showPipeDebug)
                {
                    Debug.Log(
                        "[쇠파이프] 공격 각도 또는 범위 제외: " +
                        enemy.gameObject.name
                    );
                }

                continue;
            }

            // 하나의 적에게 중복 피해 방지
            damagedEnemies.Add(enemy);

            if (enemy.TakeDamage(damage))
            {
                hitSuccess = true;

                Vector2 pushDirection =
                    (Vector2)enemy.transform.position
                    - origin;

                if (pushDirection.sqrMagnitude <
                    0.0001f)
                {
                    pushDirection = attackDirection;
                }

                ApplyKnockback(
                    enemy,
                    pushDirection,
                    true
                );

                Debug.Log(
                    "쇠파이프 적중: " +
                    enemy.gameObject.name
                );
            }
            else if (showPipeDebug)
            {
                Debug.Log(
                    "[쇠파이프] 피해 적용 거부: " +
                    enemy.gameObject.name +
                    " / 무적: " + enemy.invincible
                );
            }
        }

        if (hitSuccess &&
            CameraShake.Instance != null)
        {
            CameraShake.Instance.PipeShake();
        }
    }

    // ==============================
    // 대형 Collider 공격 판정
    // ==============================

    bool IsInsidePipeAttack(
        Collider2D target,
        Vector2 origin,
        Vector2 direction,
        float range)
    {
        float halfAngle =
            Mathf.Clamp(pipeAngle, 0f, 360f) * 0.5f;

        // 1. Collider의 가장 가까운 지점 검사
        Vector2 closestPoint =
            target.ClosestPoint(origin);

        Vector2 toClosest =
            closestPoint - origin;

        // 플레이어가 Collider 내부에 있는 경우
        if (toClosest.sqrMagnitude < 0.0001f)
        {
            return true;
        }

        if (toClosest.sqrMagnitude <= range * range)
        {
            float angle = Vector2.Angle(
                direction,
                toClosest
            );

            if (angle <= halfAngle)
            {
                return true;
            }
        }

        // 2. 공격 방향을 여러 각도로 검사
        int count = Mathf.Max(3, pipeCheckCount);

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);

            float angle = Mathf.Lerp(
                -halfAngle,
                halfAngle,
                t
            );

            Vector2 rayDirection =
                Quaternion.Euler(0f, 0f, angle)
                * direction;

            RaycastHit2D[] hits =
                Physics2D.RaycastAll(
                    origin,
                    rayDirection,
                    range,
                    enemyLayer
                );

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == target)
                {
                    return true;
                }
            }
        }

        return false;
    }

    // ==============================
    // 기존 권총 발사
    // ==============================

    void FireBullet(Vector2 shootDirection)
    {
        if (bulletPrefab == null)
            return;

        Vector2 origin = transform.position;

        Vector2 spawnPosition =
            origin + shootDirection * fireOffset;

        int damage = Mathf.Max(
            1,
            GameData.attack + pistolBonusDamage
        );

        RaycastHit2D[] muzzleHits =
            Physics2D.RaycastAll(
                origin,
                shootDirection,
                fireOffset,
                bulletHitLayers
            );

        foreach (RaycastHit2D hit in muzzleHits)
        {
            if (hit.collider == null ||
                hit.collider.isTrigger)
            {
                continue;
            }

            Transform hitTransform =
                hit.collider.transform;

            if (hitTransform == transform ||
                hitTransform.IsChildOf(transform))
            {
                continue;
            }

            Damageable target =
                hit.collider.GetComponentInParent<Damageable>();

            if (target != null &&
                target.TakeDamage(damage))
            {
                ApplyKnockback(
                    target,
                    shootDirection,
                    false
                );
            }

            return;
        }

        Bullet bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        bullet.Initialize(
            shootDirection,
            damage,
            bulletHitLayers,
            transform
        );

        Debug.Log("권총 발사!");
    }

    // ==============================
    // 기존 넉백 처리
    // ==============================

    void ApplyKnockback(
        Damageable target,
        Vector2 direction,
        bool isPipe)
    {
        EnemyKnockback knockback =
            target.GetComponent<EnemyKnockback>();

        if (knockback != null)
        {
            knockback.Apply(
                direction,
                isPipe
            );
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        EndAttack();
    }

    // ==============================
    // Scene 공격 범위 표시
    // ==============================

    void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position;

        Vector3 forward =
            Application.isPlaying &&
            playerMovement != null
            ? playerMovement.FacingVector
            : Vector2.down;

        float actualRange = Mathf.Max(
            0.01f,
            pipeRange + pipeRangePadding
        );

        float halfAngle =
            Mathf.Clamp(pipeAngle, 0f, 360f) * 0.5f;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            origin,
            actualRange
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            origin,
            origin + forward * actualRange
        );

        Vector3 previous =
            origin +
            Quaternion.Euler(
                0, 0, -halfAngle
            ) * forward * actualRange;

        Gizmos.DrawLine(origin, previous);

        for (int i = 1; i <= 20; i++)
        {
            float angle = Mathf.Lerp(
                -halfAngle,
                halfAngle,
                i / 20f
            );

            Vector3 point =
                origin +
                Quaternion.Euler(
                    0, 0, angle
                ) * forward * actualRange;

            Gizmos.DrawLine(previous, point);

            previous = point;
        }

        Gizmos.DrawLine(origin, previous);

        Gizmos.color = Color.cyan;

        Vector3 firePosition =
            origin + forward * fireOffset;

        float range =
            bulletPrefab != null
            ? bulletPrefab.maxDistance
            : 8f;

        Gizmos.DrawWireSphere(
            firePosition,
            0.06f
        );

        Gizmos.DrawLine(
            firePosition,
            firePosition + forward * range
        );
    }
}