using UnityEngine;
using System.Collections;

public class BossMissile : MonoBehaviour
{
    [Header("미사일 애니메이션")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] missileSprites;
    public float frameTime = 0.08f;

    [Header("회전 보정")]
    public float rotationOffset = 0f;

    public IEnumerator Fly(
        Vector3 start,
        Vector3 target,
        float flightTime,
        float arcHeight)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        transform.position = start;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, flightTime);

        while (elapsed < duration)
        {
            float t = Mathf.Clamp01(
                elapsed / duration);

            // 곡선 이동
            Vector3 position = Vector3.Lerp(
                start, target, t);

            position.y += Mathf.Sin(
                t * Mathf.PI) * arcHeight;

            transform.position = position;

            // 비행 방향 계산
            float nextT = Mathf.Min(
                t + 0.01f, 1f);

            Vector3 nextPosition = Vector3.Lerp(
                start, target, nextT);

            nextPosition.y += Mathf.Sin(
                nextT * Mathf.PI) * arcHeight;

            Vector3 direction =
                nextPosition - position;

            // 비행 방향으로 미사일 회전
            if (direction.sqrMagnitude > 0.000001f)
            {
                float angle = Mathf.Atan2(
                    direction.y,
                    direction.x) * Mathf.Rad2Deg;

                transform.rotation =
                    Quaternion.Euler(
                        0f,
                        0f,
                        angle - 90f + rotationOffset);
            }

            // 추진 불꽃 애니메이션
            if (spriteRenderer != null &&
                missileSprites != null &&
                missileSprites.Length > 0)
            {
                int index = Mathf.FloorToInt(
                    elapsed / Mathf.Max(0.01f, frameTime))
                    % missileSprites.Length;

                if (missileSprites[index] != null)
                    spriteRenderer.sprite =
                        missileSprites[index];
            }

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.position = target;
    }
}