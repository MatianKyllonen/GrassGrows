using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Serrated Blade (Bleed)")]
public class SerratedBladeUpgrade : Upgrade
{
    [Range(0f, 1f)] public float baseChance = 0.5f;
    [Range(0f, 1f)] public float chancePerStack = 0.15f;

    [Header("Bleed Stacks")]
    [Min(1)] public int baseBleedStacks = 1;
    [Min(0)] public int stacksPerUpgrade = 1;
    [Tooltip("Optional one-shot effect spawned on every bleed burst")]
    public GameObject burstEffect;
    public AudioClip bleedTickSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var stats = StatusStats.GetOrAdd(p);

        stats.hasBleed = true;
        p.bleedTickSFX = bleedTickSFX;

        if (burstEffect)
            stats.bleedEffect = burstEffect;

        int bleedStacks = baseBleedStacks +
                          (stack - 1) * stacksPerUpgrade;

        StatusOnHitEffect.GetOrAdd(p).SetBleed(
            Mathf.Clamp01(baseChance + (stack - 1) * chancePerStack),
            bleedStacks
        );
    }

    private void Reset()
    {
        title = "Serrated Blade";
        description = "Attacks can cause bleeding.\nBleeding enemies take burst damage every time they move.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}