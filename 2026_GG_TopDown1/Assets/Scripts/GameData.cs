public static class GameData
{
    // 플레이어 능력치
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;
    public static int keys = 0;

    // 무기 상태
    public static bool hasPipe = false;
    public static bool hasPistol = false;
    public static int equippedWeapon = 0;

    // 아이템 상태
    public static bool hasMusicBox = false;

    // 퀘스트 상태
    public static bool questStarted = false;
    public static bool questCompleted = false;
    public static int questStage = 0;

    // 씬 이동 데이터
    public static bool hasSavedData = false;

    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;
        keys = 0;

        hasPipe = false;
        hasPistol = false;
        equippedWeapon = 0;
        hasMusicBox = false;

        questStarted = false;
        questCompleted = false;
        questStage = 0;

        hasSavedData = false;
    }
}