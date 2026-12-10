using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Second Chance")]
public class SecondChanceUpgrade : Upgrade
{
    [Header("Audio")]
    public AudioClip blockHitSFX;
    public override void Apply(PlayerController p,int stack)
    {
        var fx = p.GetComponent<SecondChanceEffect>() ?? p.gameObject.AddComponent<SecondChanceEffect>();
        fx.Configure(blockHitSFX);
    }

    private void OnValidate()
    {
        rarity = Rarity.Legendary;
    }
}
