using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Chain Lightning")]
public class ChainLightningUpgrade : Upgrade
{
    public int baseJumps=2, jumpsPerStack=1, baseDamage=1, damagePerStack=1;
    public float baseRange=3f, rangePerStack=.5f;
    public GameObject lightningVisual;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<ChainLightningEffect>() ?? p.gameObject.AddComponent<ChainLightningEffect>();
        fx.Configure(baseJumps+(stack-1)*jumpsPerStack,baseDamage+(stack-1)*damagePerStack,
            baseRange+(stack-1)*rangePerStack,lightningVisual);
    }

    private void OnValidate()
    {
        title = "Chain Lightning";
        description = "Attacks chain lightning to nearby enemies. Stacks increase jumps, damage and range.";
        rarity = Rarity.Rare;
    }
}
