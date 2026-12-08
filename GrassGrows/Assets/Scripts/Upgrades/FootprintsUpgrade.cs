using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Footprints")]
public class FootprintsUpgrade : Upgrade
{
    public FireTile firePrefab;
    public float baseDuration = 1.2f;
    public float durationPerStack = 0.4f;
    public int baseDamage = 1;
    [Tooltip("+1 damage every this many stacks")]
    public int damageEvery = 2;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<FootprintsEffect>();
        if (!fx) fx = p.gameObject.AddComponent<FootprintsEffect>();

        fx.Configure(firePrefab,
            baseDuration + (stack - 1) * durationPerStack,
            baseDamage + (damageEvery > 0 ? (stack - 1) / damageEvery : 0));
    }

    private void Reset()
    {
        title = "Footprints";
        description = "Your steps leave faint flames behind you.";
        rarity = Rarity.Common;
        maxStacks = 3;
    }
}
