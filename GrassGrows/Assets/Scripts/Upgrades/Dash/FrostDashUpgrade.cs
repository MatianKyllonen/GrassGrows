
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Frost Dash")]
public class FrostDashUpgrade : Upgrade
{
    [Header("Frost")]
    [Tooltip("Frost added by every dash hit. 100 freezes.")]
    public float baseBuildup = 34f;
    public float buildupPerStack = 12f;

    [Tooltip("Optional effect shown on a frozen enemy")]
    public GameObject frozenEffect;

    [Tooltip("Optional explosion when a frozen enemy dies")]
    public GameObject shatterEffect;

    public AudioClip frostBuildSFX;
    public AudioClip freezeSFX;
    public AudioClip shatterSFX;

    // Freeze duration, shatter damage and radius come from StatusStats.

    public override void Apply(PlayerController p, int stack)
    {
        var stats = StatusStats.GetOrAdd(p);

        stats.hasFrost = true;

        // Preserve the same player audio setup as Frost Strike.
        p.frostBuildSFX = frostBuildSFX;
        p.freezeSFX = freezeSFX;

        // These were missing from the original Frost Dash setup.
        stats.shatterSFX = shatterSFX;

        if (frozenEffect)
            stats.frozenEffect = frozenEffect;

        if (shatterEffect)
            stats.shatterEffect = shatterEffect;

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
        description =
            "Dashing through enemies builds up frost. " +
            "Frozen enemies explode when they die.";

        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
