using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Damageable : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHp = 10;
    public int currentHp;

    [Header("피격 설정")]
    public bool invincible = false;

    [Header("피격 시각 효과")]
    public bool useHitEffect = false;
    public SpriteRenderer hitRenderer;
    public Color hitColor = new Color(1f, 0.2f, 0.2f, 1f);
    public float flashDuration = 0.08f;
    public int flashCount = 2;

    [Header("사망 설정")]
    public bool destroyOnDeath = true;
    public float destroyDelay = 0.2f;

    [Header("이벤트")]
    public UnityEvent onHit;
    public UnityEvent onDeath;

    public bool IsDead { get; private set; }

    private Color originalColor;
    private Coroutine hitRoutine;
    private bool colorInitialized;

    void Awake()
    {
        currentHp = maxHp;
        IsDead = false;

        if (useHitEffect && hitRenderer == null)
            hitRenderer = GetComponentInChildren<SpriteRenderer>(true);

        InitializeColor();
    }

    void InitializeColor()
    {
        if (hitRenderer == null || colorInitialized)
            return;

        originalColor = hitRenderer.color;
        colorInitialized = true;
    }

    public bool TakeDamage(int damage)
    {
        if (IsDead || invincible || damage <= 0)
            return false;

        currentHp = Mathf.Max(0, currentHp - damage);

        PlayHitEffect();
        onHit?.Invoke();

        if (currentHp <= 0)
            Die();

        return true;
    }

    public void PlayHitEffect()
    {
        if (!useHitEffect || hitRenderer == null || !isActiveAndEnabled)
            return;

        InitializeColor();
        StopHitEffect();

        hitRoutine = StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        var wait = new WaitForSecondsRealtime(
            Mathf.Max(0.01f, flashDuration));

        for (int i = 0; i < Mathf.Max(1, flashCount); i++)
        {
            if (hitRenderer == null)
                break;

            hitRenderer.color = hitColor;
            yield return wait;

            if (hitRenderer == null)
                break;

            hitRenderer.color = originalColor;
            yield return wait;
        }

        hitRoutine = null;
    }

    void StopHitEffect()
    {
        if (hitRoutine != null)
            StopCoroutine(hitRoutine);

        hitRoutine = null;

        if (colorInitialized && hitRenderer != null)
            hitRenderer.color = originalColor;
    }

    void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Enemy enemy = GetComponent<Enemy>();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (enemy != null)
            enemy.enabled = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        onDeath?.Invoke();

        if (destroyOnDeath)
            Destroy(gameObject, destroyDelay);
    }

    void OnDisable()
    {
        StopHitEffect();
    }
}