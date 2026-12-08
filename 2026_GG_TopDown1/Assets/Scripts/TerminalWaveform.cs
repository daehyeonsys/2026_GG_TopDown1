
using UnityEngine;
using UnityEngine.UI;

public class TerminalWaveform : MaskableGraphic
{
    [Header("기본 파형 설정")]
    public int pointCount = 180;
    public float amplitude = 0.35f;
    public float frequency = 8f;
    public float speed = 3f;
    public float thickness = 3f;

    [Header("대사 파형 설정")]
    public float speechAmplitude = 0.4f;
    public float speechFrequency = 22f;
    public float speechSpeed = 5f;

    [Header("파형 상태")]
    public bool isAnalyzing = true;
    public bool isSpeaking = false;

    private float waveTime;
    private float speechTime;
    private float speechDuration = 5f;
    private float speechSeed;

    public void StartAnalysis()
    {
        isAnalyzing = true;
        isSpeaking = false;
        waveTime = 0f;
    }

    public void StartSpeech(string text, float duration)
    {
        isAnalyzing = false;
        isSpeaking = true;

        speechTime = 0f;
        speechDuration = Mathf.Max(0.1f, duration);

        speechSeed = Random.Range(0f, 100f);
    }

    public void StopWave()
    {
        isAnalyzing = false;
        isSpeaking = false;

        SetVerticesDirty();
    }

    void Update()
    {
        waveTime += Time.unscaledDeltaTime * speed;

        if (isSpeaking)
        {
            speechTime += Time.unscaledDeltaTime;

            if (speechTime >= speechDuration)
                isSpeaking = false;
        }

        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;
        int count = Mathf.Max(2, pointCount);

        Vector2 previous = GetPoint(0, rect, count);

        for (int i = 1; i < count; i++)
        {
            Vector2 current = GetPoint(i, rect, count);

            DrawLine(vh, previous, current);

            previous = current;
        }
    }

    Vector2 GetPoint(int index, Rect rect, int count)
    {
        float t = (float)index / (count - 1);

        float x = Mathf.Lerp(rect.xMin, rect.xMax, t);
        float y = rect.center.y;

        // 아버지 대사 출력 중
        if (isSpeaking)
        {
            float time = speechTime * speechSpeed;

            float noise = Mathf.PerlinNoise(
                t * 18f + speechSeed,
                time * 0.8f
            );

            float envelope = Mathf.Pow(
                Mathf.Clamp01(noise * 1.4f),
                2f
            );

            float wave1 = Mathf.Sin(
                t * speechFrequency * Mathf.PI * 2f
                - time * 4f
            );

            float wave2 = Mathf.Sin(
                t * 13f * Mathf.PI * 2f
                + time * 2f
            );

            float rhythm = Mathf.PerlinNoise(
                speechSeed,
                speechTime * 4f
            );

            float fadeIn = Mathf.Clamp01(
                speechTime / 0.2f
            );

            float fadeOut = Mathf.Clamp01(
                (speechDuration - speechTime) / 0.5f
            );

            float strength =
                rhythm * fadeIn * fadeOut;

            float speechWave =
                wave1 * 0.65f + wave2 * 0.35f;

            y += speechWave
                 * envelope
                 * strength
                 * rect.height
                 * speechAmplitude;
        }

        // 음악 상자 신호 분석 중
        else if (isAnalyzing)
        {
            float envelope = Mathf.Pow(
                Mathf.Abs(
                    Mathf.Sin(t * 12f - waveTime)
                ),
                5f
            );

            float wave = Mathf.Sin(
                t * frequency * Mathf.PI * 2f
                - waveTime * 4f
            );

            y += wave
                 * envelope
                 * rect.height
                 * amplitude;
        }

        // 분석 및 대사 종료 시 일직선

        return new Vector2(x, y);
    }

    void DrawLine(
        VertexHelper vh,
        Vector2 start,
        Vector2 end)
    {
        Vector2 direction = (end - start).normalized;

        Vector2 normal = new Vector2(
            -direction.y,
            direction.x
        ) * thickness * 0.5f;

        int index = vh.currentVertCount;

        vh.AddVert(start - normal, color, Vector2.zero);
        vh.AddVert(start + normal, color, Vector2.zero);
        vh.AddVert(end + normal, color, Vector2.zero);
        vh.AddVert(end - normal, color, Vector2.zero);

        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}
