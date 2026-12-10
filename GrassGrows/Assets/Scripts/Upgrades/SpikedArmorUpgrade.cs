using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Spiked Armor")]
public class SpikedArmorUpgrade : Upgrade
{
    public int baseDamage = 5;
    public int damagePerStack = 2;
    public AudioClip retaliationSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<SpikedArmorEffect>();
        if (!fx) fx = p.gameObject.AddComponent<SpikedArmorEffect>();
        fx.Configure(baseDamage + (stack - 1) * damagePerStack, retaliationSFX);
    }

    private void Reset()
    {
        title = "Spiked Armor";
        description = "Enemies that hit you take 5 damage.";
        rarity = Rarity.Common;
        maxStacks = 3;
    }
}
