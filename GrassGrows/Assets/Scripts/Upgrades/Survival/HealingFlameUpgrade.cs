using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Healing Flame")]
public class HealingFlameUpgrade : Upgrade
{
    public FireTile firePrefab;
    public float baseDuration = 2f;
    public float durationPerStack = 0.5f;
    public int ringRadius = 1;

    // Damage comes from the shared FireStats, so there are no damage fields here any more

    public override void Apply(PlayerController p, int stack)
    {
        FireStats.GetOrAdd(p);   // makes sure the shared fire damage exists

        var fx = p.GetComponent<HealingFlameEffect>();
        if (!fx)
            fx = p.gameObject.AddComponent<HealingFlameEffect>();

        fx.Configure(firePrefab, baseDuration + (stack - 1) * durationPerStack, 0, ringRadius);
    }

    // Reset only runs when the asset is created, so you can freely edit these afterwards
    private void Reset()
    {
        title = "Healing Flame";
        description = "Healing creates a ring of damaging fire tiles around the player.";
        rarity = Rarity.Rare;
    }
}
