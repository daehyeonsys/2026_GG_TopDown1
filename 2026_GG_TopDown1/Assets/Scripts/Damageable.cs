
using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHp = 10;
    public int currentHp;

    [Header("피격 설정")]
    public bool invincible = false;

    [Header("사망 설정")]
    public bool destroyOnDeath = true;
    public float destroyDelay = 0.2f;

    [Header("이벤트")]
    public UnityEvent onHit;
    public UnityEvent onDeath;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHp = maxHp;
        IsDead = false;
    }

    public bool TakeDamage(int damage)
    {
        if (IsDead || invincible || damage <= 0)
            return false;

        currentHp -= damage;

        currentHp = Mathf.Max(0, currentHp);

        Debug.Log(
            gameObject.name +
            " 피해: " + damage +
            " / 남은 체력: " + currentHp
        );

        onHit?.Invoke();

        if (currentHp <= 0)
        {
            Die();
        }

        return true;
    }

    void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        Enemy enemy = GetComponent<Enemy>();

        if (enemy != null)
            enemy.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        foreach (Collider2D col in
                 GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        Debug.Log(gameObject.name + " 처치 완료!");

        onDeath?.Invoke();

        if (destroyOnDeath)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}
