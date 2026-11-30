using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Regeneration")]
public class RegenerationUpgrade : Upgrade
{
    public float baseInterval=60f,intervalReductionPerStack=10f,minimumInterval=5f;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<RegenerationEffect>() ?? p.gameObject.AddComponent<RegenerationEffect>();
        fx.Configure(Mathf.Max(minimumInterval,baseInterval-(stack-1)*intervalReductionPerStack));
    }

    private void OnValidate()
    {
        title = "Regeneration";
        description = "Restore 1 health over time. Each stack reduces the 60-second regeneration interval.";
        rarity = Rarity.Rare;
    }
}
