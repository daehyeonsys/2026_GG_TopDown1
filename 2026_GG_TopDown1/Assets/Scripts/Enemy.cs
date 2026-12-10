
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("추격 설정")]
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;

    [Header("순찰 설정")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 1.2f;
    public float waitTime = 1f;
    public float arrivalDistance = 0.1f;

    [Header("방향별 스프라이트")]
    public Sprite[] downSprites = new Sprite[3];
    public Sprite[] upSprites = new Sprite[3];
    public Sprite[] leftSprites = new Sprite[3];
    public Sprite[] rightSprites = new Sprite[3];

    [Header("애니메이션 설정")]
    public float frameTime = 0.2f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private EnemyKnockback knockback;

    private int patrolIndex;
    private int direction;
    private int frameIndex;

    private float waitTimer;
    private float animTimer;

    private int[] walkFrames = { 0, 1, 0, 2 };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        knockback = GetComponent<EnemyKnockback>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        // 넉백 중에는 기존 이동 중단
        if (knockback != null && knockback.IsKnockback)
            return;

        // 대화 중 이동 중단
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            StopMoving();
            return;
        }

        // 플레이어 추격
        if (player != null)
        {
            Vector2 toPlayer =
                (Vector2)player.position - rb.position;

            if (toPlayer.magnitude <= chaseRange)
            {
                Move(toPlayer, moveSpeed);
                return;
            }
        }

        Patrol();
    }

    // 자동 순찰
    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            StopMoving();
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            StopMoving();
            return;
        }

        Transform target = patrolPoints[patrolIndex];

        if (target == null)
        {
            StopMoving();
            return;
        }

        Vector2 toPoint =
            (Vector2)target.position - rb.position;

        if (toPoint.magnitude <= arrivalDistance)
        {
            patrolIndex =
                (patrolIndex + 1) % patrolPoints.Length;

            waitTimer = waitTime;
            StopMoving();
            return;
        }

        Move(toPoint, patrolSpeed);
    }

    // 적 이동
    void Move(Vector2 targetDirection, float speed)
    {
        if (targetDirection.sqrMagnitude < 0.0001f)
        {
            StopMoving();
            return;
        }

        Vector2 moveDirection = targetDirection.normalized;

        float currentSpeed = Mathf.Min(
            speed,
            targetDirection.magnitude / Time.fixedDeltaTime
        );

        rb.linearVelocity = moveDirection * currentSpeed;

        // 이동 방향 판정
        if (Mathf.Abs(moveDirection.x) >
            Mathf.Abs(moveDirection.y))
        {
            direction = moveDirection.x > 0 ? 3 : 2;
        }
        else
        {
            direction = moveDirection.y > 0 ? 1 : 0;
        }

        Animate(true);
    }

    // 이동 정지
    void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
        Animate(false);
    }

    // 이동 애니메이션
    void Animate(bool isMoving)
    {
        Sprite[] sprites = direction switch
        {
            0 => downSprites,
            1 => upSprites,
            2 => leftSprites,
            3 => rightSprites,
            _ => downSprites
        };

        if (sprites == null || sprites.Length < 3)
            return;

        if (!isMoving)
        {
            frameIndex = 0;
            animTimer = 0f;

            if (sprites[0] != null)
                sr.sprite = sprites[0];

            return;
        }

        animTimer += Time.fixedDeltaTime;

        if (animTimer >= frameTime)
        {
            animTimer = 0f;
            frameIndex =
                (frameIndex + 1) % walkFrames.Length;
        }

        Sprite currentSprite = sprites[walkFrames[frameIndex]];

        if (currentSprite != null)
            sr.sprite = currentSprite;
    }

    // Scene 화면 범위 표시
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null)
                continue;

            Gizmos.DrawWireSphere(
                patrolPoints[i].position, 0.1f);

            int next = (i + 1) % patrolPoints.Length;

            if (patrolPoints[next] != null)
            {
                Gizmos.DrawLine(
                    patrolPoints[i].position,
                    patrolPoints[next].position
                );
            }
        }
    }
}
