using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Charged Pulse")]
public class ChargedPulseUpgrade : Upgrade
{
    public float baseInterval = 0.6f;
    public float intervalReductionPerStack = 0.1f;
    public float minInterval = 0.25f;
    public int baseDamage = 1;
    [Tooltip("+1 damage every this many stacks")]
    public int damageEvery = 2;
    public GameObject pulseVisual;
    public AudioClip pulseSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<ChargedPulseEffect>();
        if (!fx) fx = p.gameObject.AddComponent<ChargedPulseEffect>();

        float interval = Mathf.Max(minInterval, baseInterval - (stack - 1) * intervalReductionPerStack);
        int damage = baseDamage + (damageEvery > 0 ? (stack - 1) / damageEvery : 0);
        fx.Configure(interval, damage, pulseVisual, pulseSFX);
    }

    private void Reset()
    {
        title = "Charged Pulse";
        description = "While charging a dash, you pulse damage to adjacent enemies.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
