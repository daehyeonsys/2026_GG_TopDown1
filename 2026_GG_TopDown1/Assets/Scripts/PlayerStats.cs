using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;

    private bool isGameOver;

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Refresh();

        if (GameData.hp <= 0)
            GameOver();
    }

    public void Refresh()
    {
        if (statText == null) return;

        statText.text =
            "체력 " + GameData.hp + " / " + GameData.maxHp +
            "\n열쇠 " + GameData.keys + " / 2";
    }

    public void AddHp(int amount)
    {
        if (isGameOver) return;

        GameData.hp = Mathf.Clamp(
            GameData.hp + amount, 0, GameData.maxHp);

        Refresh();

        if (GameData.hp <= 0)
            GameOver();
    }

    public void AddAttack(int amount)
    {
        if (isGameOver) return;

        GameData.attack += amount;
        Refresh();
    }

    public void AddPotion(int amount)
    {
        if (isGameOver) return;

        GameData.potions += amount;
        Refresh();
    }

    public void AddKey(int amount)
    {
        if (isGameOver) return;

        GameData.keys = Mathf.Clamp(
            GameData.keys + amount, 0, 2);

        Refresh();
    }

    public void Damage(int amount)
    {
        if (isGameOver) return;

        GameData.hp = Mathf.Max(
            0, GameData.hp - Mathf.Max(0, amount));

        Refresh();

        if (GameData.hp <= 0)
            GameOver();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        GameData.Reset();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}