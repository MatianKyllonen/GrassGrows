using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Serrated Blade (Bleed)")]
public class SerratedBladeUpgrade : Upgrade
{
    [Range(0f, 1f)] public float baseChance = 0.5f;
    [Range(0f, 1f)] public float chancePerStack = 0.15f;

    [Tooltip("Optional one-shot effect spawned on every bleed burst")]
    public GameObject burstEffect;
    public AudioClip bleedTickSFX;

    // Bleed damage and duration come from the shared StatusStats, so stacking this only raises the chance

    public override void Apply(PlayerController p, int stack)
    {
        var stats = StatusStats.GetOrAdd(p);
        stats.hasBleed = true;
        p.bleedTickSFX = bleedTickSFX;
        if (burstEffect) stats.bleedEffect = burstEffect;

        StatusOnHitEffect.GetOrAdd(p).SetBleed(Mathf.Clamp01(baseChance + (stack - 1) * chancePerStack));
    }

    private void Reset()
    {
        title = "Serrated Blade";
        description = "Attacks can cause bleeding.\nBleeding enemies take burst damage every time they move.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
