using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Footprints")]
public class FootprintsUpgrade : Upgrade
{
    public FireTile firePrefab;
    public float baseDuration = 1.2f;
    public float durationPerStack = 0.4f;

    public override void Apply(PlayerController p, int stack)
    {
        FireStats.GetOrAdd(p);   // makes sure the shared fire damage exists

        var fx = p.GetComponent<FootprintsEffect>();
        if (!fx) fx = p.gameObject.AddComponent<FootprintsEffect>();

        fx.Configure(firePrefab, baseDuration + (stack - 1) * durationPerStack);
    }

    private void Reset()
    {
        title = "Footprints";
        description = "Your steps leave faint flames behind you.";
        rarity = Rarity.Common;
        maxStacks = 3;
    }
}
