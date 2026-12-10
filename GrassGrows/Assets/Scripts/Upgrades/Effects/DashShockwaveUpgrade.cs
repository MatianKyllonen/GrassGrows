using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Dash Shockwave")]
public class DashShockwaveUpgrade : Upgrade
{
    public int baseRadius=2,radiusPerStack=1,baseKnockback=1,knockbackPerStack=0;
    public GameObject shockwavePrefab;
    public AudioClip shockwaveSFX;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<DashShockwaveEffect>() ?? p.gameObject.AddComponent<DashShockwaveEffect>();
        fx.Configure(baseRadius+(stack-1)*radiusPerStack,baseKnockback+(stack-1)*knockbackPerStack,shockwavePrefab,shockwaveSFX);
    }
}
