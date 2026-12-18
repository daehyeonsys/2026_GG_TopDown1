using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PowerEffect : MonoBehaviour
{
    [Header("전력 방출 스프라이트")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] effectSprites;

    [Header("재생 설정")]
    public float frameTime = 0.12f;

    private float elapsed;
    private bool playing;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    void OnEnable()
    {
        elapsed = 0f;
        playing = false;

        if (effectSprites == null ||
            effectSprites.Length == 0)
        {
            Debug.LogError("전력 방출 스프라이트 연결 필요");
            Destroy(gameObject);
            return;
        }

        spriteRenderer.color = Color.white;
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = effectSprites[0];

        playing = true;
    }

    void Update()
    {
        if (!playing)
            return;

        elapsed += Time.deltaTime;

        int frame = Mathf.FloorToInt(
            elapsed / Mathf.Max(0.01f, frameTime)
        );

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