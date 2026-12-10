
public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;

    public static bool hasPipe;
    public static bool hasPistol;
    public static int equippedWeapon;
    public static bool hasMusicBox;

    public static bool questStarted;
    public static bool questCompleted;
    public static int questStage;

    public static bool hasSavedData;

    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;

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
