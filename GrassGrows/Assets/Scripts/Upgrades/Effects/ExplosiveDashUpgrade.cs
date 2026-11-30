using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Explosive Dash")]
public class ExplosiveDashUpgrade : Upgrade
{
    public int baseDamage=2,damagePerStack=1,baseRadius=1,radiusPerStack=0;
    public GameObject explosionPrefab;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<ExplosiveDashEffect>() ?? p.gameObject.AddComponent<ExplosiveDashEffect>();
        fx.Configure(baseDamage+(stack-1)*damagePerStack,baseRadius+(stack-1)*radiusPerStack,explosionPrefab);
    }

    private void OnValidate()
    {
        title = "Explosive Dash";
        description = "Your dash ends in an explosion.";
        rarity = Rarity.Rare;
    }
}
