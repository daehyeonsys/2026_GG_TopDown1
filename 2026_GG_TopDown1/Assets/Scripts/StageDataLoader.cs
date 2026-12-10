
using UnityEngine;

public class StageDataLoader : MonoBehaviour
{
    public WeaponSystem weaponSystem;
    public ItemPickupUI itemPickupUI;
    public MainQuestManager questManager;

    void Awake()
    {
        if (!GameData.hasSavedData)
            return;

        weaponSystem.hasPipe = GameData.hasPipe;
        weaponSystem.hasPistol = GameData.hasPistol;
        weaponSystem.equippedWeapon = GameData.equippedWeapon;

        itemPickupUI.hasMusicBox = GameData.hasMusicBox;

        questManager.questStarted = GameData.questStarted;
        questManager.questCompleted = GameData.questCompleted;
        questManager.questStage = GameData.questStage;

        Debug.Log("스테이지 데이터 불러오기 완료!");
    }
}
