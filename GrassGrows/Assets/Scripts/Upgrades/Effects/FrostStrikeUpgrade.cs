using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Frost Strike")]
public class FrostStrikeUpgrade : Upgrade
{
    [Tooltip("Frost added by every hit. 100 freezes, so 34 freezes on the third hit.")]
    public float baseBuildup = 34f;
    public float buildupPerStack = 12f;

    [Tooltip("Optional effect shown on a frozen enemy")]
    public GameObject frozenEffect;
    [Tooltip("Optional explosion when a frozen enemy dies")]
    public GameObject shatterEffect;
    public AudioClip frostBuildSFX;
    public AudioClip freezeSFX;
    public AudioClip shatterSFX;

    // Freeze duration, shatter damage and radius come from the shared StatusStats

    public override void Apply(PlayerController p, int stack)
    {
        var stats = StatusStats.GetOrAdd(p);
        stats.hasFrost = true;
        p.frostBuildSFX = frostBuildSFX;
        p.freezeSFX = freezeSFX;
        stats.shatterSFX = shatterSFX;
        if (frozenEffect) stats.frozenEffect = frozenEffect;
        if (shatterEffect) stats.shatterEffect = shatterEffect;

        StatusOnHitEffect.GetOrAdd(p).SetFrost(baseBuildup + (stack - 1) * buildupPerStack);
    }

    private void Reset()
    {
        title = "Frost Strike";
        description = "Attacks build up frost. Frosty enemies slow down, then freeze solid.\nFrozen enemies explode when they die.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
