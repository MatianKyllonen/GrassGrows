using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Healing Flame")]
public class HealingFlameUpgrade : Upgrade
{
    public FireTile firePrefab;
    public float baseDuration=2f,durationPerStack=.5f;
    public int baseDamage=1,damagePerStack=1,ringRadius=1;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<HealingFlameEffect>() ?? p.gameObject.AddComponent<HealingFlameEffect>();
        fx.Configure(firePrefab,baseDuration+(stack-1)*durationPerStack,
            baseDamage+(stack-1)*damagePerStack,ringRadius);
    }

    private void OnValidate()
    {
        title = "Healing Flame";
        description = "Healing creates a ring of damaging fire tiles around the player.";
        rarity = Rarity.Rare;
    }
}
