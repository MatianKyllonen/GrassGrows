using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Blood Pact")]
public class BloodPactUpgrade : Upgrade
{
    [Tooltip("Attack hits needed for 1 temp health")]
    public int attackHitsPerPoint = 4;
    [Tooltip("Dashes that hit an enemy needed for 1 temp health")]
    public int dashesPerPoint = 1;
    [Tooltip("Kills needed for 1 temp health")]
    public int killsPerPoint = 3;

    public override bool IsAvailable(PlayerController p) => !p.GetComponent<BloodPactEffect>();

    public override void Apply(PlayerController p, int stack)
    {
        p.AddMaxHealth(1 - p.maxHealth);

        var fx = p.GetComponent<BloodPactEffect>();
        if (!fx) fx = p.gameObject.AddComponent<BloodPactEffect>();
        fx.Configure(attackHitsPerPoint, dashesPerPoint, killsPerPoint);
    }

    private void Reset()
    {
        title = "Blood Pact";
        description = "Max health becomes 1.\nAttacks, dashes and kills grant temporary health.";
        rarity = Rarity.Legendary;
        maxStacks = 1;
    }
}
