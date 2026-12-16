using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class LandingShockwave : MonoBehaviour
{
    public float duration = 0.6f;
    public float maxRadius = 4f;
    public float lineWidth = 0.12f;
    public int segments = 64;

    public Color waveColor =
        new Color(1f, 0.8f, 0.5f, 0.8f);

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();

        lr.useWorldSpace = false;
        lr.loop = true;
        lr.positionCount = segments;
        lr.enabled = false;
    }

    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(AnimateWave());
    }

    IEnumerator AnimateWave()
    {
        lr.enabled = true;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            float radius = Mathf.Lerp(
                0.2f, maxRadius, t
            );

            Color color = waveColor;
            color.a *= 1f - t;

            lr.startColor = color;
            lr.endColor = color;

            lr.startWidth = lineWidth * (1f - t);
            lr.endWidth = lineWidth * (1f - t);

            for (int i = 0; i < segments; i++)
            {
                float angle =
                    i * Mathf.PI * 2f / segments;

                lr.SetPosition(i, new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f
                ));
            }

            yield return null;
        }

        lr.enabled = false;
    }
}