using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Whirlwind")]
public class WhirlwindUpgrade : Upgrade
{
    public int baseWidth=3,widthPerStack=2;
    [Range(.05f,1f)] public float extraCellDamage=.5f;
    public float damagePerStack=.15f;
    public GameObject shockwavePrefab;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<WhirlwindEffect>() ?? p.gameObject.AddComponent<WhirlwindEffect>();
        fx.Configure(baseWidth+(stack-1)*widthPerStack,extraCellDamage,1f+(stack-1)*damagePerStack,shockwavePrefab);
    }

    private void OnValidate()
    {
        title = "Whirlwind";
        description = "Your attack hits a wider horizontal area. Extra cells spawn shockwaves and deal reduced damage.";
        rarity = Rarity.Rare;
    }
}
