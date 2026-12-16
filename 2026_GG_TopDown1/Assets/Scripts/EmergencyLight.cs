using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class EmergencyLight : MonoBehaviour
{
    public float minIntensity = 0.2f;
    public float maxIntensity = 2f;
    public float blinkSpeed = 3f;

    private Light2D light2D;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
    }

    void Update()
    {
        float t = (Mathf.Sin(
            Time.time * blinkSpeed
        ) + 1f) * 0.5f;

        light2D.intensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            t
        );
    }
}