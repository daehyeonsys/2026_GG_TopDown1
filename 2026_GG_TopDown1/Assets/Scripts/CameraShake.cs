
using UnityEngine;

[DefaultExecutionOrder(10000)]
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance
    {
        get;
        private set;
    }

    [Header("카메라 흔들림 설정")]
    public float pipeShakeStrength = 0.12f;
    public float pipeShakeDuration = 0.15f;

    public float pistolShakeStrength = 0.06f;
    public float pistolShakeDuration = 0.08f;

    private float remainingTime;
    private float totalDuration;
    private float strength;

    private Vector3 lastOffset;

    void OnEnable()
    {
        Instance = this;
    }

    void Update()
    {
        RemoveOffset();
    }

    void LateUpdate()
    {
        if (remainingTime <= 0f)
            return;

        if (Time.timeScale <= 0f)
        {
            remainingTime = 0f;
            return;
        }

        float fade = Mathf.Clamp01(
            remainingTime / totalDuration
        );

        Vector2 offset =
            Random.insideUnitCircle *
            strength * fade;

        lastOffset = new Vector3(
            offset.x,
            offset.y,
            0f
        );

        transform.localPosition += lastOffset;

        remainingTime -= Time.deltaTime;
    }

    public void Shake(
        float duration,
        float amount
    )
    {
        if (duration <= 0f || amount <= 0f)
            return;

        totalDuration = duration;
        remainingTime = duration;
        strength = amount;
    }

    public void PipeShake()
    {
        Shake(
            pipeShakeDuration,
            pipeShakeStrength
        );
    }

    public void PistolShake()
    {
        Shake(
            pistolShakeDuration,
            pistolShakeStrength
        );
    }

    void RemoveOffset()
    {
        transform.localPosition -= lastOffset;
        lastOffset = Vector3.zero;
    }

    void OnDisable()
    {
        RemoveOffset();

        remainingTime = 0f;

        if (Instance == this)
            Instance = null;
    }
}
