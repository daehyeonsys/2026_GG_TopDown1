using UnityEngine;

public class BossIdle : MonoBehaviour
{
    [Header("대기 스프라이트")]
    public Sprite[] idleSprites = new Sprite[4];

    [Header("애니메이션 속도")]
    public float frameTime = 0.25f;

    private SpriteRenderer sr;
    private float timer;
    private int frameIndex;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (idleSprites.Length > 0)
            sr.sprite = idleSprites[0];
    }

    void Update()
    {
        if (idleSprites == null || idleSprites.Length == 0)
            return;

        timer += Time.deltaTime;

        if (timer >= frameTime)
        {
            timer = 0f;

            frameIndex =
                (frameIndex + 1) % idleSprites.Length;

            sr.sprite = idleSprites[frameIndex];
        }
    }
}