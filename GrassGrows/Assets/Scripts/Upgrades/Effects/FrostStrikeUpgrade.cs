using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Frost Strike")]
public class FrostStrikeUpgrade : Upgrade
{
    [Range(0,1)] public float baseChance=.2f, chancePerStack=.05f;
    public float baseDuration=1.5f,durationPerStack=.5f,baseSlow=.25f,slowPerStack=.1f;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<FrostStrikeEffect>() ?? p.gameObject.AddComponent<FrostStrikeEffect>();
        fx.Configure(Mathf.Clamp01(baseChance+(stack-1)*chancePerStack),
            baseDuration+(stack-1)*durationPerStack,Mathf.Clamp(baseSlow+(stack-1)*slowPerStack,.05f,.9f));
    }

    private void OnValidate()
    {
        title = "Frost Strike";
        description = "Attacks have a chance to slow enemies. Stacks increase slow strength and duration.";
        rarity = Rarity.Rare;
    }
}
