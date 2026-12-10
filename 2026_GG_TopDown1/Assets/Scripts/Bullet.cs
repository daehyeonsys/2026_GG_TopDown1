
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("총알 설정")]
    public float speed = 12f;
    public float maxDistance = 8f;

    private Vector2 direction;
    private int damage;
    private float traveledDistance;
    private LayerMask hitLayers;
    private Transform owner;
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
        traveledDistance = 0f;

        float angle = Mathf.Atan2(direction.y, direction.x)
                      * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        float remaining = maxDistance - traveledDistance;

        if (remaining <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        float distance = Mathf.Min(
            speed * Time.deltaTime, remaining);

        if (distance <= 0f) return;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            transform.position, direction, distance, hitLayers);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null || hit.collider.isTrigger)
                continue;

            Transform t = hit.collider.transform;

            // 플레이어 자신의 충돌 무시
            if (owner != null &&
                (t == owner || t.IsChildOf(owner)))
                continue;

            Damageable target =
                hit.collider.GetComponentInParent<Damageable>();

            if (target != null)
            {
                if (target.TakeDamage(damage))
                {
                    // 권총 넉백 적용
                    EnemyKnockback knockback =
                        target.GetComponent<EnemyKnockback>();

                    if (knockback != null)
                        knockback.Apply(direction, false);

                    Debug.Log("권총 적중: " + target.name);
                }
            }
            else
            {
                Debug.Log("총알이 장애물에 충돌했습니다.");
            }

            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(direction * distance);
        traveledDistance += distance;

        if (traveledDistance >= maxDistance)
            Destroy(gameObject);
    }
}
