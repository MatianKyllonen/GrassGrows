using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Adrenaline")]
public class AdrenalineUpgrade : Upgrade
{
    public float baseBoost = 0.3f;
    public float boostPerStack = 0.1f;
    public float baseDuration = 2f;
    public float durationPerStack = 0.5f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<AdrenalineEffect>();
        if (!fx) fx = p.gameObject.AddComponent<AdrenalineEffect>();
        fx.Configure(baseBoost + (stack - 1) * boostPerStack, baseDuration + (stack - 1) * durationPerStack);
    }

    private void Reset()
    {
        title = "Adrenaline";
        description = "Taking a hit refreshes your dash and briefly speeds you up.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
