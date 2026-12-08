using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Pin")]
public class PinUpgrade : Upgrade
{
    public float baseDuration = 0.8f;
    public float durationPerStack = 0.3f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<PinEffect>();
        if (!fx) fx = p.gameObject.AddComponent<PinEffect>();
        fx.Configure(baseDuration + (stack - 1) * durationPerStack);
    }

    private void Reset()
    {
        title = "Pin";
        description = "Your attacks pin enemies in place for a moment.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
