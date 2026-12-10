using UnityEngine;

public class Stage3Key : MonoBehaviour
{
    public BossDoor bossDoor;

    private bool collected;

    void OnTriggerStay2D(Collider2D other)
    {
        if (collected) return;

        if (!other.CompareTag("Player"))
            return;

        if (bossDoor == null || !bossDoor.checkedDoor)
            return;

        if (GameData.keys >= 2 || GameData.hp <= 0)
            return;

        PlayerStats stats =
            other.GetComponentInParent<PlayerStats>();

        if (stats == null)
            stats = FindFirstObjectByType<PlayerStats>();

        if (stats == null) return;

        collected = true;

        stats.AddKey(1);

        Debug.Log(
            "열쇠 획득 : " + GameData.keys + " / 2");

        Destroy(gameObject);
    }
}