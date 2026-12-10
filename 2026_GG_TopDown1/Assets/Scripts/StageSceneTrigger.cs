
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSceneTrigger : MonoBehaviour
{
    public string nextScene = "PlayScene_Stage3";
    public int requiredQuestStage = 6;

    public MainQuestManager questManager;
    public WeaponSystem weaponSystem;
    public ItemPickupUI itemPickupUI;

    private bool loading;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || loading)
            return;

        if (questManager == null ||
            questManager.questStage < requiredQuestStage)
            return;

        if (weaponSystem == null || itemPickupUI == null)
        {
            Debug.LogError("데이터 저장 연결을 확인하세요.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogError("씬 등록을 확인하세요.");
            return;
        }

        loading = true;

        GameData.hasPipe = weaponSystem.hasPipe;
        GameData.hasPistol = weaponSystem.hasPistol;
        GameData.equippedWeapon = weaponSystem.equippedWeapon;

        GameData.hasMusicBox = itemPickupUI.hasMusicBox;

        GameData.questStarted = questManager.questStarted;
        GameData.questCompleted = questManager.questCompleted;
        GameData.questStage = questManager.questStage;

        GameData.hasSavedData = true;

        SceneManager.LoadScene(nextScene);
    }
}
