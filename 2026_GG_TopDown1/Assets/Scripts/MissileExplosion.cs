using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class MissileExplosion : MonoBehaviour
{
    [Header("폭발 애니메이션")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] explosionSprites;

    [Header("재생 설정")]
    public float frameTime = 0.1f;

    private Coroutine animationRoutine;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    void OnEnable()
    {
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        animationRoutine = StartCoroutine(PlayExplosion());
    }

    IEnumerator PlayExplosion()
    {
        if (explosionSprites == null ||
            explosionSprites.Length == 0)
        {
            Debug.LogError("폭발 스프라이트 연결 필요");

            Destroy(gameObject);
            yield break;
        }

        spriteRenderer.enabled = true;
        spriteRenderer.color = Color.white;

        // 첫 번째 프레임부터 마지막까지 재생
        for (int i = 0; i < explosionSprites.Length; i++)
        {
            spriteRenderer.sprite = explosionSprites[i];

            Debug.Log("폭발 프레임 재생: " + (i + 1));

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, frameTime));
        }

        // 마지막 프레임 재생 후 화면에서 제거
        spriteRenderer.enabled = false;

        animationRoutine = null;

        Destroy(gameObject);
    }

    void OnDisable()
    {
        StopAllCoroutines();
        animationRoutine = null;
    }
}