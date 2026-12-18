using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("게임 시작 씬")]
    public string firstSceneName = "PlayScene_0";

    private bool isLoading = false;

    void Start()
    {
        Time.timeScale = 1f;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void StartGame()
    {
        if (isLoading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(firstSceneName))
        {
            Debug.LogError("씬 등록 확인: " + firstSceneName);
            return;
        }

        isLoading = true;

        Time.timeScale = 1f;

        GameData.Reset();

        SceneManager.LoadScene(firstSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}