using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Momentum")]
public class MomentumUpgrade : Upgrade
{
    [Tooltip("Speed gained per consecutive step")]
    public float bonusPerStep = 0.06f;
    public float bonusPerStepPerStack = 0.02f;
    public int maxSteps = 5;
    [Tooltip("Longer than this between steps resets the bonus")]
    public float resetDelay = 0.35f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<MomentumEffect>();
        if (!fx) fx = p.gameObject.AddComponent<MomentumEffect>();
        fx.Configure(bonusPerStep + (stack - 1) * bonusPerStepPerStack, maxSteps, resetDelay);
    }

    private void Reset()
    {
        title = "Momentum";
        description = "Stepping in one direction builds speed. Turning resets it.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
