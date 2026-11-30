using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Blood Harvest")]
public class BloodHarvestUpgrade : Upgrade
{
    [Range(0,1)] public float baseChance=.15f,chancePerStack=.05f;
    public int healAmount=1;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<BloodHarvestEffect>() ?? p.gameObject.AddComponent<BloodHarvestEffect>();
        fx.Configure(Mathf.Clamp01(baseChance+(stack-1)*chancePerStack),healAmount);
    }

    private void OnValidate()
    {
        title = "Blood Harvest";
        description = "Killing enemies has a chance to restore health.";
        rarity = Rarity.Rare;
    }
}
