using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Flame Slash")]
public class FlameSlashUpgrade : Upgrade
{
    public FireTile firePrefab;

    public float baseDuration = 2f;
    public float durationPerStack = 1f;

    // Damage comes from the shared FireStats, so there are no damage fields here any more

    public override void Apply(PlayerController p, int stack)
    {
        FireStats.GetOrAdd(p);   // makes sure the shared fire damage exists

        var fx = p.GetComponent<AttackFireTileEffect>();
        if (!fx)
            fx = p.gameObject.AddComponent<AttackFireTileEffect>();

        float duration = baseDuration + (stack - 1) * durationPerStack;

        fx.Configure(firePrefab.gameObject, duration, 0);   // 0 = no per-source bonus
    }
}
