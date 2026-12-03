
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;

    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Refresh();

        if (GameData.hp <= 0)
        {
            GameOver();
        }
    }

    // 플레이어 능력치 UI 갱신
    public void Refresh()
    {
        if (statText == null)
            return;

        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;

        statText.text = a + b + "\n물약 " + GameData.potions;
    }

    // 체력 회복
    public void AddHp(int amount)
    {
        if (isGameOver)
            return;

        GameData.hp += amount;

        GameData.hp = Mathf.Clamp(
            GameData.hp, 0, GameData.maxHp
        );

        Refresh();

        if (GameData.hp <= 0)
        {
            GameOver();
        }
    }

    // 공격력 증가
    public void AddAttack(int amount)
    {
        if (isGameOver)
            return;

        GameData.attack += amount;
        Refresh();
    }

    // 물약 획득
    public void AddPotion(int amount)
    {
        if (isGameOver)
            return;

        GameData.potions += amount;
        Refresh();
    }

    // 플레이어 피해 처리
    public void Damage(int amount)
    {
        if (isGameOver)
            return;

        GameData.hp -= Mathf.Max(0, amount);
        GameData.hp = Mathf.Max(0, GameData.hp);

        Refresh();

        if (GameData.hp <= 0)
        {
            GameOver();
        }
    }

    // 게임 오버
    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("GameOverPanel이 연결되지 않았습니다.");
        }

        Time.timeScale = 0f;
    }

    // 게임 다시 시작
    public void Restart()
    {
        Time.timeScale = 1f;

        GameData.Reset();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
