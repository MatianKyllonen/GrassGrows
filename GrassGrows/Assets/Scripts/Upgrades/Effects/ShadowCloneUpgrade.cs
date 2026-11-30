using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Shadow Clone")]
public class ShadowCloneUpgrade : Upgrade
{
    public float baseDamageFraction=.35f,damagePerStack=.15f;
    public GameObject cloneVisual;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<ShadowCloneEffect>() ?? p.gameObject.AddComponent<ShadowCloneEffect>();
        fx.Configure(baseDamageFraction+(stack-1)*damagePerStack,cloneVisual);
    }

    private void OnValidate()
    {
        title = "Shadow Clone";
        description = "A shadow clone repeats your attacks. Stacks increase clone damage.";
        rarity = Rarity.Legendary;
    }
}
