
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyKnockback : MonoBehaviour
{
    [Header("넉백 설정")]
    public bool enableKnockback = true;

    public float pipeForce = 4f;
    public float pipeDuration = 0.15f;

    public float pistolForce = 1.5f;
    public float pistolDuration = 0.08f;

    private Rigidbody2D rb;
    private Damageable health;
    private float timer;
    private Vector2 velocity;

    public bool IsKnockback => timer > 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Damageable>();
    }

    public void Apply(Vector2 direction, bool isPipe)
    {
        if (!enableKnockback ||
            (health != null && health.IsDead))
            return;

        float force = isPipe ? pipeForce : pistolForce;
        timer = isPipe ? pipeDuration : pistolDuration;

        velocity = direction.normalized * force;
    }

    void FixedUpdate()
    {
        if (!IsKnockback)
            return;

        if (health != null && health.IsDead)
        {
            timer = 0f;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = velocity;
        timer -= Time.fixedDeltaTime;

        if (timer <= 0f)
            rb.linearVelocity = Vector2.zero;
    }
}
