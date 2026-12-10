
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
            playerMovement = GetComponent<TopDownPlayerFixed>();

        if (weaponSystem == null)
            weaponSystem = GetComponent<WeaponSystem>();

        if (attackAnimation == null)
            attackAnimation = GetComponent<PlayerAttackAnimation>();

        if (dialogueBox == null)
            dialogueBox = playerMovement.dialogueBox;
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

        if (IsCombatBlocked() || Time.time < nextAttackTime)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
            TryAttack();
    }

    bool IsCombatBlocked() =>
        Time.timeScale <= 0f ||
        GameData.hp <= 0 ||
        !playerMovement.isActiveAndEnabled ||
        (dialogueBox != null && dialogueBox.isOpen) ||
        (terminalPanel != null && terminalPanel.activeInHierarchy);

    void TryAttack()
    {
        int weapon = weaponSystem.equippedWeapon;

        if (weapon == 3 && weaponSystem.hasPipe)
            StartCoroutine(Attack(3));

        else if (weapon == 4 && weaponSystem.hasPistol)
        {
            if (bulletPrefab == null)
            {
                Debug.LogError("Bullet Prefab이 연결되지 않았습니다.");
                return;
            }

            StartCoroutine(Attack(4));
        }
    }

    // 공통 공격 및 애니메이션
    IEnumerator Attack(int weapon)
    {
        bool isPipe = weapon == 3;

        float cooldown = isPipe ? pipeCooldown : pistolCooldown;
        float windup = isPipe ? pipeWindup : pistolWindup;
        float recovery = isPipe ? pipeRecovery : pistolRecovery;
        float hitTime = isPipe ? pipeHitFrameTime : pistolFireFrameTime;

        isAttacking = true;
        playerMovement.SetAttacking(true);
        nextAttackTime = Time.time + cooldown;

        int direction = playerMovement.FacingDirection;
        Vector2 attackDirection = playerMovement.FacingVector;

        ShowFrame(weapon, direction, 0);
        yield return new WaitForSeconds(Mathf.Max(0.01f, windup));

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
                CameraShake.Instance.PistolShake();
        }

        yield return new WaitForSeconds(Mathf.Max(0.01f, hitTime));

        ShowFrame(weapon, direction, 2);

        yield return new WaitForSeconds(
            Mathf.Max(0.01f, recovery - hitTime));

        EndAttack();
    }

    void ShowFrame(int weapon, int direction, int frame)
    {
        if (attackAnimation != null)
            attackAnimation.ShowFrame(weapon, direction, frame);
    }

    void EndAttack()
    {
        isAttacking = false;

        if (playerMovement != null)
            playerMovement.SetAttacking(false);
    }

    // 쇠파이프 공격
    void PerformPipeHit(Vector2 attackDirection)
    {
        Vector2 origin = transform.position;

        Collider2D[] targets = Physics2D.OverlapCircleAll(
            origin, pipeRange, enemyLayer);

        HashSet<Damageable> damagedEnemies = new HashSet<Damageable>();

        int damage = Mathf.Max(1, GameData.attack + pipeBonusDamage);
        bool hitSuccess = false;

        foreach (Collider2D target in targets)
        {
            if (target.isTrigger)
                continue;

            Damageable enemy = target.GetComponentInParent<Damageable>();

            if (enemy == null || enemy.IsDead)
                continue;

            Vector2 toEnemy = target.ClosestPoint(origin) - origin;

            if (Vector2.Angle(attackDirection, toEnemy) > pipeAngle * 0.5f)
                continue;

            if (!damagedEnemies.Add(enemy))
                continue;

            if (enemy.TakeDamage(damage))
            {
                hitSuccess = true;

                // 쇠파이프 넉백
                Vector2 pushDirection =
                    (Vector2)enemy.transform.position - origin;

                if (pushDirection.sqrMagnitude < 0.0001f)
                    pushDirection = attackDirection;

                ApplyKnockback(enemy, pushDirection, true);

                Debug.Log("쇠파이프 적중: " + enemy.gameObject.name);
            }
        }

        if (hitSuccess && CameraShake.Instance != null)
            CameraShake.Instance.PipeShake();
    }

    // 권총 발사
    void FireBullet(Vector2 shootDirection)
    {
        if (bulletPrefab == null)
            return;

        Vector2 origin = transform.position;
        Vector2 spawnPosition = origin + shootDirection * fireOffset;

        int damage = Mathf.Max(1, GameData.attack + pistolBonusDamage);

        RaycastHit2D[] muzzleHits = Physics2D.RaycastAll(
            origin, shootDirection, fireOffset, bulletHitLayers);

        foreach (RaycastHit2D hit in muzzleHits)
        {
            if (hit.collider == null || hit.collider.isTrigger)
                continue;

            Transform hitTransform = hit.collider.transform;

            if (hitTransform == transform ||
                hitTransform.IsChildOf(transform))
                continue;

            Damageable target =
                hit.collider.GetComponentInParent<Damageable>();

            // 총구 바로 앞의 적에게 피해 및 넉백 적용
            if (target != null && target.TakeDamage(damage))
                ApplyKnockback(target, shootDirection, false);

            return;
        }

        Bullet bullet = Instantiate(
            bulletPrefab, spawnPosition, Quaternion.identity);

        bullet.Initialize(
            shootDirection, damage, bulletHitLayers, transform);

        Debug.Log("권총 발사!");
    }

    // 공통 넉백 처리
    void ApplyKnockback(
        Damageable target, Vector2 direction, bool isPipe)
    {
        EnemyKnockback knockback =
            target.GetComponent<EnemyKnockback>();

        if (knockback != null)
            knockback.Apply(direction, isPipe);
    }

    void OnDisable()
    {
        StopAllCoroutines();
        EndAttack();
    }

    // Scene 화면 공격 범위 표시
    void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position;

        Vector3 forward = Application.isPlaying && playerMovement != null
            ? playerMovement.FacingVector
            : Vector2.down;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, pipeRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, origin + forward * pipeRange);

        Vector3 previous = origin +
            Quaternion.Euler(0, 0, -pipeAngle * 0.5f)
            * forward * pipeRange;

        Gizmos.DrawLine(origin, previous);

        for (int i = 1; i <= 20; i++)
        {
            float angle = Mathf.Lerp(
                -pipeAngle * 0.5f, pipeAngle * 0.5f, i / 20f);

            Vector3 point = origin +
                Quaternion.Euler(0, 0, angle)
                * forward * pipeRange;

            Gizmos.DrawLine(previous, point);
            previous = point;
        }

        Gizmos.DrawLine(origin, previous);

        Gizmos.color = Color.cyan;

        Vector3 firePosition = origin + forward * fireOffset;
        float range = bulletPrefab != null ? bulletPrefab.maxDistance : 8f;

        Gizmos.DrawWireSphere(firePosition, 0.06f);
        Gizmos.DrawLine(firePosition, firePosition + forward * range);
    }
}
