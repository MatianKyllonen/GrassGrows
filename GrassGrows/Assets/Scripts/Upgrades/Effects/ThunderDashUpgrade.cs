using UnityEngine;
[CreateAssetMenu(menuName = "Upgrades/Thunder Dash")]
public class ThunderDashUpgrade : Upgrade
{
    public int baseDamage = 1, damagePerStack = 1;
    public float debuffDuration = 2f;
    public GameObject lightningVisual;
    public AudioClip lightningSFX;
    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<ThunderDashEffect>() ?? p.gameObject.AddComponent<ThunderDashEffect>();
        fx.Configure(baseDamage + (stack - 1) * damagePerStack, debuffDuration, lightningVisual, lightningSFX);
    }

    private void OnValidate()
    {

    }
}
