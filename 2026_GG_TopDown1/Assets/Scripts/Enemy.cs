
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("기존 추격 설정")]
    public float moveSpeed = 2f;
    public float chaseRange = 5f;
    public Transform player;
    public DialogueBox dialogueBox;

    [Header("자동 순찰 설정")]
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

    private int patrolIndex = 0;
    private int direction = 0;
    private int frameIndex = 0;

    private float waitTimer = 0f;
    private float animTimer = 0f;

    private int[] walkFrames = { 0, 1, 0, 2 };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        // 대화 중 이동 정지
        if (dialogueBox != null && dialogueBox.isOpen)
        {
            StopMoving();
            return;
        }

        // 플레이어 감지 및 추격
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

        // 플레이어가 감지 범위 밖이면 순찰
        Patrol();
    }

    void Patrol()
    {
        if (patrolPoints == null ||
            patrolPoints.Length == 0)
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

    void Move(Vector2 targetDirection, float speed)
    {
        if (targetDirection.sqrMagnitude < 0.0001f)
        {
            StopMoving();
            return;
        }

        Vector2 moveDirection =
            targetDirection.normalized;

        float currentSpeed = Mathf.Min(
            speed,
            targetDirection.magnitude / Time.fixedDeltaTime
        );

        rb.linearVelocity =
            moveDirection * currentSpeed;

        // 이동 방향 확인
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

    void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
        Animate(false);
    }

    void Animate(bool moving)
    {
        Sprite[] sprites = downSprites;

        switch (direction)
        {
            case 0:
                sprites = downSprites;
                break;

            case 1:
                sprites = upSprites;
                break;

            case 2:
                sprites = leftSprites;
                break;

            case 3:
                sprites = rightSprites;
                break;
        }

        if (sprites == null || sprites.Length < 3)
            return;

        if (!moving)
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

        int index = walkFrames[frameIndex];

        if (sprites[index] != null)
        {
            sr.sprite = sprites[index];
        }
    }

    // Scene 화면에서 순찰 경로 표시
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, chaseRange
        );

        if (patrolPoints == null)
            return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null)
                continue;

            Gizmos.DrawSphere(
                patrolPoints[i].position, 0.15f
            );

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
