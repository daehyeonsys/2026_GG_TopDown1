
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyHitEffect : MonoBehaviour
{
    [Header("피격 점멸 설정")]
    public SpriteRenderer spriteRenderer;
    public Color hitColor = new Color(1f, 0.25f, 0.25f, 1f);
    public float flashDuration = 0.1f;

    [Header("찌그러짐 효과")]
    public bool useSquash = true;
    public float squashX = 1.15f;
    public float squashY = 0.85f;
    public float stretchX = 0.95f;
    public float stretchY = 1.05f;
    public float stretchDuration = 0.04f;
    public float recoveryDuration = 0.06f;

    [Header("타격 파티클")]
    public ParticleSystem hitParticlePrefab;
    public Vector3 particleOffset = Vector3.zero;

    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine hitRoutine;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        originalColor = spriteRenderer.color;
        originalScale = spriteRenderer.transform.localScale;
    }

    public void PlayHitEffect()
    {
        if (!isActiveAndEnabled)
            return;

        // 타격 파티클 생성
        if (hitParticlePrefab != null)
        {
            Instantiate(
                hitParticlePrefab,
                transform.position + particleOffset,
                Quaternion.identity
            );
        }

        // 기존 피격 효과 초기화
        if (hitRoutine != null)
            StopAllCoroutines();

        ResetEffect();
        hitRoutine = StartCoroutine(HitEffect());
    }

    IEnumerator HitEffect()
    {
        spriteRenderer.color = hitColor;

        if (useSquash)
        {
            spriteRenderer.transform.localScale =
                Vector3.Scale(originalScale,
                    new Vector3(squashX, squashY, 1f));
        }

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = originalColor;

        if (useSquash)
        {
            Vector3 stretchScale = Vector3.Scale(
                originalScale,
                new Vector3(stretchX, stretchY, 1f));

            yield return ScaleTo(stretchScale, stretchDuration);
            yield return ScaleTo(originalScale, recoveryDuration);
        }

        ResetEffect();
        hitRoutine = null;
    }

    IEnumerator ScaleTo(Vector3 target, float duration)
    {
        Vector3 start = spriteRenderer.transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            spriteRenderer.transform.localScale =
                Vector3.Lerp(start, target, elapsed / duration);

            yield return null;
        }

        spriteRenderer.transform.localScale = target;
    }

    void ResetEffect()
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.color = originalColor;
        spriteRenderer.transform.localScale = originalScale;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        hitRoutine = null;
        ResetEffect();
    }
}
