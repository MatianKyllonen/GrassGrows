using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Temp Health Duration")]
public class TempHealthDurationUpgrade : Upgrade
{
    public float secondsPerStack = 3f;

    public override void Apply(PlayerController p, int stack)
    {
        TemporaryHealth.GetOrAdd(p).durationBonus = secondsPerStack * stack;
    }

    private void Reset()
    {
        title = "Lingering Light";
        description = "Temporary health lasts longer.";
        rarity = Rarity.Common;
        maxStacks = 3;
    }
}
