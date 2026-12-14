
using UnityEngine;

[CreateAssetMenu(menuName = "Dash Upgrades/Poison Dash")]
public class PoisonDashUpgrade : Upgrade
{
    public AudioClip poisonTickSFX;

    public override void Apply(PlayerController p, int stack)
    {
        StatusStats stats = StatusStats.GetOrAdd(p);
        stats.hasPoison = true;

        DashStatusEffect.GetOrAdd(p).ConfigurePoison(
            poisonTickSFX
        );
    }

    private void Reset()
    {
        title = "Toxic Dash";
        description = "Dashing through enemies applies poison.";
        rarity = Rarity.Rare;
        maxStacks = 1;
    }
}
