using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SunRayAnimation : MonoBehaviour
{
    public float moveAmount = 0.03f;
    public float moveSpeed = 0.3f;

    public float rotationAmount = 0.8f;

    public float minAlpha = 0.2f;
    public float maxAlpha = 0.4f;
    public float fadeSpeed = 0.5f;

    private SpriteRenderer sr;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    void Update()
    {
        float t = Time.time;

        float movement =
            Mathf.Sin(t * moveSpeed) * moveAmount;

        transform.localPosition =
            startPosition + new Vector3(movement, 0, 0);

        float rotation =
            Mathf.Sin(t * moveSpeed) * rotationAmount;

        transform.localRotation =
            startRotation * Quaternion.Euler(0, 0, rotation);

        Color color = sr.color;

        color.a = Mathf.Lerp(
            minAlpha,
            maxAlpha,
            (Mathf.Sin(t * fadeSpeed) + 1f) / 2f
        );

        sr.color = color;
    }
}