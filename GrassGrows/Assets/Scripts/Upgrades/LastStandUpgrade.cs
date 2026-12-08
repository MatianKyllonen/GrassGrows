using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Last Stand")]
public class LastStandUpgrade : Upgrade
{
    public float multiplier = 2f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<LastStandEffect>();
        if (!fx) fx = p.gameObject.AddComponent<LastStandEffect>();
        fx.Configure(multiplier);
    }

    private void Reset()
    {
        title = "Last Stand";
        description = "While at 1 health, you deal double damage.";
        rarity = Rarity.Epic;
        maxStacks = 1;
    }
}
