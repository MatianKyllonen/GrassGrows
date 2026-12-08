using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Scholar")]
public class ScholarUpgrade : Upgrade
{
    public float bonusPerStack = 0.1f;

    public override void Apply(PlayerController p, int stack)
    {
        if (PlayerProgression.Instance)
            PlayerProgression.Instance.xpMultiplier = 1f + bonusPerStack * stack;
    }

    private void Reset()
    {
        title = "Scholar";
        description = "+10% XP from kills.";
        rarity = Rarity.Common;
        maxStacks = 5;
    }
}
