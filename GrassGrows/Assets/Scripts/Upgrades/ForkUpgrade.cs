using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Fork")]
public class ForkUpgrade : Upgrade
{
    public float baseMultiplier = 1.5f;
    public float multiplierPerStack = 0.25f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<ForkEffect>();
        if (!fx) fx = p.gameObject.AddComponent<ForkEffect>();
        fx.Configure(baseMultiplier + (stack - 1) * multiplierPerStack);
    }

    private void Reset()
    {
        title = "Fork";
        description = "A dash that hits 2 or more enemies deals bonus damage to each.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
