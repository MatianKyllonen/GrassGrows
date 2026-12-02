using UnityEngine;
[CreateAssetMenu(menuName = "Upgrades/Regeneration")]
public class RegenerationUpgrade : Upgrade
{
    public float baseInterval = 60f, intervalReductionPerStack = 10f, minimumInterval = 5f;
    public GameObject regenerationEffect;
    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<RegenerationEffect>() ?? p.gameObject.AddComponent<RegenerationEffect>();
        fx.Configure(Mathf.Max(minimumInterval, baseInterval - (stack - 1) * intervalReductionPerStack), regenerationEffect);
    }


}
