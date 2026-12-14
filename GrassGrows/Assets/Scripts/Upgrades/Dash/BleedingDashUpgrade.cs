
using UnityEngine;

[CreateAssetMenu(menuName = "Dash Upgrades/Bleeding Dash")]
public class BleedingDashUpgrade : Upgrade
{
    [Header("Bleed")]
    [Min(1)] public int baseStacks = 1;
    [Min(0)] public int stacksPerUpgrade = 1;

    public AudioClip bleedTickSFX;

    public override void Apply(PlayerController p, int stack)
    {
        StatusStats stats = StatusStats.GetOrAdd(p);
        stats.hasBleed = true;

        int stacks = baseStacks +
                     (stack - 1) * stacksPerUpgrade;

        DashStatusEffect.GetOrAdd(p).ConfigureBleed(
            stacks,
            bleedTickSFX
        );
    }

    private void Reset()
    {
        title = "Bleeding Dash";
        description = "Dashing through enemies applies bleed.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
