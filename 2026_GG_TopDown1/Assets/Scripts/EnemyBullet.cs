using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 6f;
    public float maxDistance = 8f;

    private Vector2 direction;
    private int damage;
    private float traveled;
    private Transform owner;
    private LayerMask hitLayers;
    private bool initialized;

    public void Initialize(
        Vector2 shootDirection,
        int attackDamage,
        LayerMask collisionLayers,
        Transform shooter)
    {
        direction = shootDirection.normalized;
        damage = attackDamage;
        hitLayers = collisionLayers;
        owner = shooter;
        initialized = true;

        float angle = Mathf.Atan2(
            direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        if (!initialized) return;

        float distance = Mathf.Min(
            speed * Time.deltaTime,
            maxDistance - traveled);

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            transform.position,
            direction,
            distance,
            hitLayers);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null) continue;

            if (owner != null &&
                (hit.transform == owner ||
                 hit.transform.IsChildOf(owner)))
                continue;

            if (hit.collider.isTrigger)
                continue;

            PlayerStats stats =
                hit.collider.GetComponentInParent<PlayerStats>();

            if (stats != null)
            {
                stats.Damage(damage);
                Destroy(gameObject);
                return;
            }

            Destroy(gameObject);
            return;
        }

        transform.position +=
            (Vector3)(direction * distance);

        traveled += distance;

        if (traveled >= maxDistance)
            Destroy(gameObject);
    }
}