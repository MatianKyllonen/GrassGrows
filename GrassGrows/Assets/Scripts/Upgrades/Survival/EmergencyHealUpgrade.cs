using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Emergency Heal")]
public class EmergencyHealUpgrade : Upgrade
{
    [Range(0f, 1f)] public float baseThreshold = 0.25f;
    [Range(0f, 1f)] public float thresholdPerStack = 0.1f;
    public int healAmount = 1;
    public GameObject healEffect;
    public AudioClip emergencyHealSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<EmergencyHealEffect>();
        if (!fx) fx = p.gameObject.AddComponent<EmergencyHealEffect>();
        fx.Configure(baseThreshold + (stack - 1) * thresholdPerStack, healAmount, healEffect, emergencyHealSFX);
    }

    private void Reset()
    {
        title = "Emergency Heal";
        description = "When health drops to 25% or below, heal 1.\nOnce per level.";
        rarity = Rarity.Epic;
        maxStacks = 2;
    }
}
