using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Overheal")]
public class OverhealUpgrade : Upgrade
{
    [Tooltip("Temp points per overflowed point. Rises by 1 every 2 stacks after the first.")]
    public int basePoints = 1;

    public override void Apply(PlayerController p, int stack)
    {
        p.allowOverheal = true;

        var fx = p.GetComponent<OverhealEffect>();
        if (!fx) fx = p.gameObject.AddComponent<OverhealEffect>();
        fx.Configure(basePoints + (stack - 1) / 2);
    }

    private void Reset()
    {
        title = "Overheal";
        description = "Healing at full health becomes temporary health.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
