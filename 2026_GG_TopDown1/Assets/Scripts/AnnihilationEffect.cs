using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnnihilationEffect : MonoBehaviour
{
    [Header("이펙트 스프라이트")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] effectSprites;

    [Header("애니메이션 설정")]
    public float frameTime = 0.15f;

    private float elapsed;
    private bool playing;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponent<SpriteRenderer>();
        }
    }

    void OnEnable()
    {
        elapsed = 0f;
        playing = true;

        if (effectSprites == null ||
            effectSprites.Length == 0)
        {
            Debug.LogError("섬멸 이펙트 스프라이트 연결 필요");

            Destroy(gameObject);
            return;
        }

        spriteRenderer.enabled = true;
        spriteRenderer.color = Color.white;
        spriteRenderer.sprite = effectSprites[0];
    }

    void Update()
    {
        if (!playing)
            return;

        elapsed += Time.deltaTime;

        int frame = Mathf.FloorToInt(
            elapsed / Mathf.Max(0.01f, frameTime)
        );

        // 마지막 프레임 이후 자동 제거
        if (frame >= effectSprites.Length)
        {
            playing = false;
            spriteRenderer.enabled = false;

            Destroy(gameObject);
            return;
        }

        spriteRenderer.sprite = effectSprites[frame];
    }
}