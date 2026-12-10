using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Venom Coating (Poison)")]
public class VenomCoatingUpgrade : Upgrade
{
    [Range(0f, 1f)] public float baseChance = 0.5f;
    [Range(0f, 1f)] public float chancePerStack = 0.15f;

    [Tooltip("Optional looping effect shown on a poisoned enemy")]
    public GameObject poisonedEffect;
    public AudioClip poisonTickSFX;

    // Poison damage and duration come from the shared StatusStats, so stacking this only raises the chance

    public override void Apply(PlayerController p, int stack)
    {
        var stats = StatusStats.GetOrAdd(p);
        stats.hasPoison = true;
        p.poisonTickSFX = poisonTickSFX;
        if (poisonedEffect) stats.poisonEffect = poisonedEffect;

        StatusOnHitEffect.GetOrAdd(p).SetPoison(Mathf.Clamp01(baseChance + (stack - 1) * chancePerStack));
    }

    private void Reset()
    {
        title = "Venom Coating";
        description = "Attacks can poison enemies.\nPoison deals steady damage for a long time, even if the enemy stands still.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
