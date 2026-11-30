using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Meteor Strike")]
public class MeteorStrikeUpgrade : Upgrade
{
    public int baseAttacksRequired=5, reductionPerStack=1, baseDamage=5, damagePerStack=2, radius=2;
    public GameObject meteorPrefab;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<MeteorStrikeEffect>() ?? p.gameObject.AddComponent<MeteorStrikeEffect>();
        fx.Configure(Mathf.Max(1,baseAttacksRequired-(stack-1)*reductionPerStack),
            baseDamage+(stack-1)*damagePerStack,radius,meteorPrefab);
    }

    private void OnValidate()
    {
        title = "Meteor Strike";
        description = "Every few attacks that hit an enemy, a meteor strikes a random enemy and deals area damage. Stacks reduce required attacks.";
        rarity = Rarity.Legendary;
    }
}
