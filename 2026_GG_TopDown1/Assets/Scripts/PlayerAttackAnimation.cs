
using UnityEngine;

[RequireComponent(typeof(TopDownPlayerFixed))]
public class PlayerAttackAnimation : MonoBehaviour
{
    [Header("플레이어 이동 시스템")]
    public TopDownPlayerFixed playerMovement;

    [Header("쇠파이프 공격 - 아래")]
    public Sprite[] pipeAttackDown = new Sprite[3];

    [Header("쇠파이프 공격 - 위")]
    public Sprite[] pipeAttackUp = new Sprite[3];

    [Header("쇠파이프 공격 - 왼쪽")]
    public Sprite[] pipeAttackLeft = new Sprite[3];

    [Header("쇠파이프 공격 - 오른쪽")]
    public Sprite[] pipeAttackRight = new Sprite[3];

    [Header("권총 공격 - 아래")]
    public Sprite[] pistolAttackDown = new Sprite[3];

    [Header("권총 공격 - 위")]
    public Sprite[] pistolAttackUp = new Sprite[3];

    [Header("권총 공격 - 왼쪽")]
    public Sprite[] pistolAttackLeft = new Sprite[3];

    [Header("권총 공격 - 오른쪽")]
    public Sprite[] pistolAttackRight = new Sprite[3];

    void Awake()
    {
        if (playerMovement == null)
        {
            playerMovement =
                GetComponent<TopDownPlayerFixed>();
        }
    }

    public void ShowFrame(
        int weapon,
        int direction,
        int frame
    )
    {
        Sprite[] sprites =
            GetAttackSprites(weapon, direction);

        if (sprites == null ||
            frame < 0 ||
            frame >= sprites.Length)
        {
            return;
        }

        if (sprites[frame] != null)
        {
            playerMovement.SetAttackSprite(
                sprites[frame]
            );
        }
    }

    Sprite[] GetAttackSprites(
        int weapon,
        int direction
    )
    {
        // 쇠파이프
        if (weapon == 3)
        {
            switch (direction)
            {
                case 0: return pipeAttackDown;
                case 1: return pipeAttackUp;
                case 2: return pipeAttackLeft;
                case 3: return pipeAttackRight;
            }
        }

        // 권총
        if (weapon == 4)
        {
            switch (direction)
            {
                case 0: return pistolAttackDown;
                case 1: return pistolAttackUp;
                case 2: return pistolAttackLeft;
                case 3: return pistolAttackRight;
            }
        }

        return null;
    }
}
