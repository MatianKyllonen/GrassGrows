using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Thunder Dash")]
public class ThunderDashUpgrade : Upgrade
{
    public int baseDamage=1,damagePerStack=1;
    public float debuffDuration=2f;
    public GameObject lightningVisual;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<ThunderDashEffect>() ?? p.gameObject.AddComponent<ThunderDashEffect>();
        fx.Configure(baseDamage+(stack-1)*damagePerStack,debuffDuration,lightningVisual);
    }

    private void OnValidate()
    {
        title = "Thunder Dash";
        description = "Dashing releases lightning along its path, damaging and briefly slowing enemies.";
        rarity = Rarity.Rare;
    }
}
