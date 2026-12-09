using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Fire Trail")]
public class FireTrailUpgrade : Upgrade
{
    public FireTile firePrefab;
    public float baseDuration = 2f;
    public float durationPerStack = 1f;

    public override void Apply(PlayerController p, int stack)
    {
        var fx = p.GetComponent<FireTrailEffect>();
        if (!fx) fx = p.gameObject.AddComponent<FireTrailEffect>();

        FireStats.GetOrAdd(p);
        float duration = baseDuration + (stack - 1) * durationPerStack;
        fx.Configure(firePrefab, baseDuration + (stack - 1) * durationPerStack, 0);
    }
}