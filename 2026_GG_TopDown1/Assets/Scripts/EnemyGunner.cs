using UnityEngine;
using System.Collections;

public class EnemyGunner : MonoBehaviour
{
    [Header("플레이어")]
    public Transform player;
    public DialogueBox dialogueBox;

    [Header("이동 및 공격 설정")]
    public float moveSpeed = 1.5f;
    public float chaseRange = 6f;
    public float attackRange = 4f;
    public float attackCooldown = 2f;
    public float aimTime = 0.5f;
    public float frameTime = 0.2f;

    [Header("이동 스프라이트")]
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    [Header("공격 스프라이트")]
    public Sprite[] attackDown;
    public Sprite[] attackUp;
    public Sprite[] attackLeft;
    public Sprite[] attackRight;

    [Header("총알 설정")]
    public GameObject bulletPrefab;
    public LayerMask bulletHitLayers;
    public int bulletDamage = 1;
    public float fireOffset = 0.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Damageable health;
    private EnemyKnockback knockback;

    private bool attacking;
    private float nextAttack;
    private int direction;
    private float timer;
    private int frame;

    private int[] walkFrames = { 0, 1, 0, 2 };

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        health = GetComponent<Damageable>();
        knockback = GetComponent<EnemyKnockback>();
    }

    void Start()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (dialogueBox == null)
            dialogueBox = FindFirstObjectByType<DialogueBox>();
    }

    bool CannotAttack()
    {
        return player == null ||
            GameData.hp <= 0 ||
            (health != null && health.IsDead) ||
            (dialogueBox != null && dialogueBox.isOpen);
    }

    void FixedUpdate()
    {
        if (knockback != null && knockback.IsKnockback)
            return;

        if (CannotAttack() || attacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 delta =
            (Vector2)player.position - rb.position;

        float distance = delta.magnitude;

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;

            SetDirection(delta);
            ShowSprite(GetSprites(false), 0);

            if (Time.time >= nextAttack)
                StartCoroutine(Attack());

            return;
        }

        if (distance <= chaseRange)
        {
            SetDirection(delta);

            rb.linearVelocity =
                delta.normalized * moveSpeed;

            timer += Time.fixedDeltaTime;

            if (timer >= frameTime)
            {
                timer = 0f;
                frame = (frame + 1) % walkFrames.Length;
            }

            ShowSprite(
                GetSprites(false),
                walkFrames[frame]);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            ShowSprite(GetSprites(false), 0);
        }
    }

    IEnumerator Attack()
    {
        attacking = true;
        rb.linearVelocity = Vector2.zero;

        Sprite[] sprites = GetSprites(true);

        // 조준
        ShowSprite(sprites, 0);

        yield return new WaitForSeconds(aimTime);

        if (CannotAttack() ||
            (knockback != null && knockback.IsKnockback))
        {
            attacking = false;
            yield break;
        }

        Vector2 shootDirection =
            ((Vector2)player.position -
             (Vector2)transform.position).normalized;

        SetDirection(shootDirection);
        sprites = GetSprites(true);

        // 발사
        ShowSprite(sprites, 1);
        FireBullet(shootDirection);

        yield return new WaitForSeconds(0.15f);

        // 반동
        if (health == null || !health.IsDead)
            ShowSprite(sprites, 2);

        yield return new WaitForSeconds(0.2f);

        nextAttack = Time.time + attackCooldown;
        attacking = false;
    }

    void FireBullet(Vector2 shootDirection)
    {
        if (bulletPrefab == null) return;

        Vector2 spawnPosition =
            (Vector2)transform.position +
            shootDirection * fireOffset;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity);

        EnemyBullet enemyBullet =
            bullet.GetComponent<EnemyBullet>();

        if (enemyBullet != null)
        {
            enemyBullet.Initialize(
                shootDirection,
                bulletDamage,
                bulletHitLayers,
                transform);
        }
        else
        {
            Destroy(bullet);
        }
    }

    void SetDirection(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            direction = delta.x > 0 ? 3 : 2;
        else
            direction = delta.y > 0 ? 1 : 0;
    }

    Sprite[] GetSprites(bool attack)
    {
        switch (direction)
        {
            case 0:
                return attack ? attackDown : downSprites;
            case 1:
                return attack ? attackUp : upSprites;
            case 2:
                return attack ? attackLeft : leftSprites;
            case 3:
                return attack ? attackRight : rightSprites;
        }

        return downSprites;
    }

    void ShowSprite(Sprite[] sprites, int index)
    {
        if (sprites != null &&
            index < sprites.Length &&
            sprites[index] != null)
        {
            sr.sprite = sprites[index];
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, chaseRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, attackRange);
    }
}