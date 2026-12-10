using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Checkmate")]
public class CheckmateUpgrade : Upgrade
{
    public int baseDamage = 3;
    public int damagePerStack = 2;
    [Tooltip("Explosion radius grows by 1 at this stack (0 = never)")]
    public int radiusUpgradeAt = 3;
    public GameObject markPrefab;        // shown on the marked enemy
    public GameObject explosionPrefab;
    public AudioClip checkmateSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<CheckmateEffect>();
        if (!fx) fx = p.gameObject.AddComponent<CheckmateEffect>();

        int radius = 1 + (radiusUpgradeAt > 0 && stack >= radiusUpgradeAt ? 1 : 0);
        fx.Configure(baseDamage + (stack - 1) * damagePerStack, radius, markPrefab, explosionPrefab, checkmateSFX);
    }

    private void Reset()
    {
        title = "Checkmate";
        description = "Your last attack marks an enemy.\nKilling it with a dash causes an explosion and refreshes your dash.";
        rarity = Rarity.Legendary;
        maxStacks = 3;
    }
}
