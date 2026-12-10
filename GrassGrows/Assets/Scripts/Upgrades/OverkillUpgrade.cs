using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Overkill")]
public class OverkillUpgrade : Upgrade
{
    [Range(0f, 2f)] public float baseFraction = 0.5f;
    [Range(0f, 1f)] public float fractionPerStack = 0.25f;
    [Tooltip("Splash radius grows by 1 at this stack (0 = never)")]
    public int radiusUpgradeAt = 3;
    public GameObject splashVisual;
    public GameObject upgradedSplashVisual;
    public AudioClip overkillSFX;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<OverkillEffect>();
        if (!fx) fx = p.gameObject.AddComponent<OverkillEffect>();

        int radius = 1 + (radiusUpgradeAt > 0 && stack >= radiusUpgradeAt ? 1 : 0);
        fx.Configure(baseFraction + (stack - 1) * fractionPerStack, radius, splashVisual, upgradedSplashVisual, overkillSFX);
    }

    private void Reset()
    {
        title = "Overkill";
        description = "Excess damage on a kill splashes to nearby enemies.";
        rarity = Rarity.Rare;
        maxStacks = 3;
    }
}
