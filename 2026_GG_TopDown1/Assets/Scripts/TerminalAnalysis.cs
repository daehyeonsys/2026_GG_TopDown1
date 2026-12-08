
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TerminalAnalysis : MonoBehaviour
{
    [Header("신호 분석 UI")]
    public TerminalWaveform waveform;
    public Image progressBar;
    public TMP_Text progressText;
    public TMP_Text statusText;
    public GameObject progressBackground;

    [Header("분석 설정")]
    public float analysisTime = 8f;
    public float completeWaitTime = 1.5f;

    [Header("음성 기록 UI")]
    public GameObject audioLogPanel;
    public TMP_Text audioLogTitle;
    public TMP_Text audioStatusText;
    public TMP_Text subtitleText;
    public TMP_Text exitText;

    [Header("자막 설정")]
    public float subtitleDuration = 5f;
    public float subtitlePause = 0.4f;

    [TextArea(2, 4)]
    public string[] subtitles = new string[]
    {
        "미아... 네가 이 기록을 듣고 있다면,",

        "아마 나는 돌아가지 못했겠구나.",

        "군용 로봇들이 통제를 벗어난 건 단순한 사고가 아니었어.",

        "모든 로봇은 하나의 중앙 제어 시설과 연결되어 있단다.",

        "음악 상자에 숨겨둔 신호는 그곳의 제어 시스템을 해제할 수 있는 열쇠야.",

        "부디 이 기록이 올바른 사람에게 전달되기를...",

        "미아, 마지막까지 함께해 주지 못해서 미안하구나."
    };

    public bool isFinished = false;

    private Coroutine analysisCoroutine;

    void OnEnable()
    {
        isFinished = false;

        if (audioLogPanel != null)
            audioLogPanel.SetActive(false);

        if (exitText != null)
            exitText.gameObject.SetActive(false);

        if (progressBackground != null)
            progressBackground.SetActive(true);

        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(true);
            progressBar.fillAmount = 0f;
        }

        if (progressText != null)
        {
            progressText.gameObject.SetActive(true);
            progressText.text = "0%";
        }

        if (statusText != null)
        {
            statusText.gameObject.SetActive(true);
            statusText.text = "음악 상자 신호 분석 중...";
        }

        if (waveform != null)
            waveform.StartAnalysis();

        analysisCoroutine =
            StartCoroutine(AnalyzeSignal());
    }

    IEnumerator AnalyzeSignal()
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, analysisTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            if (progressBar != null)
                progressBar.fillAmount = progress;

            if (progressText != null)
            {
                progressText.text =
                    Mathf.FloorToInt(progress * 100f)
                    + "%";
            }

            yield return null;
        }

        if (progressBar != null)
            progressBar.fillAmount = 1f;

        if (progressText != null)
            progressText.text = "100%";

        if (statusText != null)
        {
            statusText.text =
                "분석 완료 - 숨겨진 음성 기록 발견";
        }

        if (waveform != null)
            waveform.StopWave();

        yield return new WaitForSecondsRealtime(
            completeWaitTime
        );

        yield return StartCoroutine(PlayAudioLog());

        analysisCoroutine = null;
    }

    IEnumerator PlayAudioLog()
    {
        // 기존 분석 UI 숨기기
        if (progressBar != null)
            progressBar.gameObject.SetActive(false);

        if (progressBackground != null)
            progressBackground.SetActive(false);

        if (progressText != null)
            progressText.gameObject.SetActive(false);

        if (statusText != null)
            statusText.gameObject.SetActive(false);

        // 음성 기록 UI 활성화
        if (audioLogPanel != null)
            audioLogPanel.SetActive(true);

        if (audioLogTitle != null)
            audioLogTitle.text = "RECOVERED AUDIO LOG";

        if (audioStatusText != null)
            audioStatusText.text = "● PLAYING";

        if (subtitleText != null)
            subtitleText.text = "";

        if (exitText != null)
            exitText.gameObject.SetActive(false);

        // 아버지 대사 순차 출력
        if (subtitles != null)
        {
            foreach (string line in subtitles)
            {
                float duration = Mathf.Max(
                    0.1f,
                    subtitleDuration
                );

                // 자막 출력
                if (subtitleText != null)
                    subtitleText.text = line;

                // 대사에 맞춰 새로운 파형 시작
                if (waveform != null)
                {
                    waveform.StartSpeech(
                        line,
                        duration
                    );
                }

                yield return new WaitForSecondsRealtime(
                    duration
                );

                // 대사 사이에 잠시 파형 정지
                if (waveform != null)
                    waveform.StopWave();

                yield return new WaitForSecondsRealtime(
                    Mathf.Max(0f, subtitlePause)
                );
            }
        }

        // 음성 기록 종료
        if (waveform != null)
            waveform.StopWave();

        if (audioStatusText != null)
            audioStatusText.text = "● END";

        if (subtitleText != null)
            subtitleText.text =
                "음성 기록이 종료되었습니다.";

        if (exitText != null)
        {
            exitText.text = "E : 단말기 종료";
            exitText.gameObject.SetActive(true);
        }

        isFinished = true;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        analysisCoroutine = null;

        if (waveform != null)
            waveform.StopWave();
    }
}
