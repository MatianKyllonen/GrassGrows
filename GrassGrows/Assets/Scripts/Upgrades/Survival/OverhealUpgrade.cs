
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Overheal")]
public class OverhealUpgrade : Upgrade
{
    [Tooltip("Maximum temporary health at the first stack.")]
    public int baseCap = 3;

    [Tooltip("Additional temporary health capacity per stack.")]
    public int capPerStack = 1;

    public override void Apply(PlayerController p, int stack)
    {
        p.allowOverheal = true;

        var fx = p.GetComponent<OverhealEffect>();
        if (!fx)
            fx = p.gameObject.AddComponent<OverhealEffect>();

        fx.Configure(baseCap + (stack - 1) * capPerStack);
    }

    private void Reset()
    {
        title = "Overheal";
        description = "Healing at full health grants temporary health. Stacks increase its maximum capacity.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
