
using UnityEngine;

[CreateAssetMenu(menuName = "Dash Upgrades/Frost Dash")]
public class FrostDashUpgrade : Upgrade
{
    [Header("Frost")]
    public float baseBuildup = 35f;
    public float buildupPerStack = 15f;

    public AudioClip frostBuildSFX;
    public AudioClip freezeSFX;

    public override void Apply(PlayerController p, int stack)
    {
        StatusStats stats = StatusStats.GetOrAdd(p);
        stats.hasFrost = true;

        float buildup = baseBuildup +
                        (stack - 1) * buildupPerStack;

        DashStatusEffect.GetOrAdd(p).ConfigureFrost(
            buildup,
            frostBuildSFX,
            freezeSFX
        );
    }

    private void Reset()
    {
        title = "Frost Dash";
        description = "Dashing through enemies builds frost.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
