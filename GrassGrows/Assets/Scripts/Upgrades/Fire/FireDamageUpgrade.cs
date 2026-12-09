using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Fire Damage")]
public class FireDamageUpgrade : Upgrade
{
    [Tooltip("Fire damage gained per stack. Affects every fire source, including tiles already on the ground.")]
    public int damagePerStack = 1;

    [Tooltip("Only offer this card once the player owns a fire upgrade. Turn off to test it on its own.")]
    public bool onlyWithFireSource = true;

    public override bool IsAvailable(PlayerController p) =>
        !onlyWithFireSource || p.TryGetComponent<FireStats>(out _);

    public override void Apply(PlayerController p, int stack)
    {
        FireStats.GetOrAdd(p).bonusDamage = damagePerStack * stack;
    }

    private void Reset()
    {
        title = "Hotter Flames";
        description = "All fire deals +1 damage.";
        rarity = Rarity.Common;
        maxStacks = 5;
    }
}
