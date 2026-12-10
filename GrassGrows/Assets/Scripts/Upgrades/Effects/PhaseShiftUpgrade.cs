using UnityEngine;
[CreateAssetMenu(menuName = "Upgrades/Phase Shift")]
public class PhaseShiftUpgrade : Upgrade
{
    public float baseStunDuration = .5f, stunPerStack = .15f;
    public AudioClip stunPulseSFX;
    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<PhaseShiftEffect>() ?? p.gameObject.AddComponent<PhaseShiftEffect>();
        fx.Configure(baseStunDuration + (stack - 1) * stunPerStack, stunPulseSFX);
    }
}
