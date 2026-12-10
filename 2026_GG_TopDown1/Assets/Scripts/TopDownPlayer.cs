
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class TopDownPlayerFixed : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 4f;
    public float frameTime = 0.15f;

    [Header("기본 캐릭터 스프라이트")]
    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;

    [Header("대화 시스템")]
    public DialogueBox dialogueBox;

    [Header("무기 시스템")]
    public WeaponSystem weaponSystem;

    private Vector2 moveInput;
    private Vector2 facingDir = Vector2.down;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private Sprite[] currentSprites;
    private int frameIndex = 0;
    private float frameTimer = 0f;

    private int previousWeapon = -1;
    private int previousDirection = -1;

    // 공격 상태
    public bool IsAttacking { get; private set; }

    // 현재 바라보는 방향
    public int FacingDirection => GetDirection();

    public Vector2 FacingVector
    {
        get
        {
            switch (GetDirection())
            {
                case 0: return Vector2.down;
                case 1: return Vector2.up;
                case 2: return Vector2.left;
                case 3: return Vector2.right;
            }

            return Vector2.down;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (weaponSystem == null)
        {
            weaponSystem = GetComponent<WeaponSystem>();
        }

        currentSprites = downSprites;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        if (!IsAttacking && moveInput != Vector2.zero)
        {
            facingDir = moveInput;
        }
    }

    // 공격 시작 및 종료
    public void SetAttacking(bool attacking)
    {
        IsAttacking = attacking;

        if (attacking)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;

            if (moveInput != Vector2.zero)
                facingDir = moveInput;
        }
    }

    // 공격 스프라이트 표시
    public void SetAttackSprite(Sprite sprite)
    {
        if (sprite != null)
        {
            sr.sprite = sprite;
        }
    }

    void Update()
    {
        // 공격 중에는 걷기 애니메이션 정지
        if (IsAttacking)
            return;

        Vector2 movement = moveInput;

        if (dialogueBox != null && dialogueBox.isOpen)
        {
            movement = Vector2.zero;
        }

        int direction = GetDirection();

        int currentWeapon = 0;

        if (weaponSystem != null)
        {
            currentWeapon = weaponSystem.equippedWeapon;
        }

        if (currentWeapon != previousWeapon ||
            direction != previousDirection)
        {
            frameIndex = 0;
            frameTimer = 0f;

            previousWeapon = currentWeapon;
            previousDirection = direction;
        }

        currentSprites = GetCurrentSprites(direction);

        if (currentSprites == null ||
            currentSprites.Length == 0)
        {
            return;
        }

        if (movement != Vector2.zero)
        {
            frameTimer -= Time.deltaTime;

            if (frameTimer <= 0f)
            {
                frameTimer = Mathf.Max(0.01f, frameTime);
                frameIndex++;

                if (frameIndex >= currentSprites.Length)
                {
                    frameIndex = 0;
                }
            }
        }
        else
        {
            frameIndex = 0;
            frameTimer = 0f;
        }

        if (frameIndex >= currentSprites.Length)
        {
            frameIndex = 0;
        }

        if (currentSprites[frameIndex] != null)
        {
            sr.sprite = currentSprites[frameIndex];
        }
    }

    void FixedUpdate()
    {
        // 공격 중 이동 정지
        if (IsAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 movement = moveInput;

        if (dialogueBox != null && dialogueBox.isOpen)
        {
            movement = Vector2.zero;
        }

        rb.linearVelocity = movement * moveSpeed;
    }

    int GetDirection()
    {
        if (Mathf.Abs(facingDir.x) > Mathf.Abs(facingDir.y))
        {
            return facingDir.x < 0 ? 2 : 3;
        }

        return facingDir.y > 0 ? 1 : 0;
    }

    Sprite[] GetCurrentSprites(int direction)
    {
        if (weaponSystem != null &&
            weaponSystem.equippedWeapon != 0)
        {
            Sprite[] weaponSprites =
                weaponSystem.GetSprites(direction);

            if (weaponSprites != null &&
                weaponSprites.Length > 0 &&
                weaponSprites[0] != null)
            {
                return weaponSprites;
            }
        }

        switch (direction)
        {
            case 0: return downSprites;
            case 1: return upSprites;
            case 2: return leftSprites;
            case 3: return rightSprites;
        }

        return downSprites;
    }
}
