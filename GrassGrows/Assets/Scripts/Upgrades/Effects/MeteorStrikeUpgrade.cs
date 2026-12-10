
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Meteor Strike")]
public class MeteorStrikeUpgrade : Upgrade
{
    [Header("Meteor")]
    public int baseAttacksRequired = 5;
    public int reductionPerStack = 1;

    public int baseDamage = 5;
    public int damagePerStack = 2;

    public int radius = 2;

    public GameObject meteorPrefab;
    public AudioClip meteorImpactSFX;

    [Header("Meteor Fire Tiles")]
    public FireTile fireTilePrefab;

    public float baseFireDuration = 2f;
    public float fireDurationPerStack = 0.5f;

    public int baseFireDamage = 1;
    public int fireDamagePerStack = 1;

    public override void Apply(PlayerController p, int stack)
    {
        if (!p)
            return;

        var fx = p.GetComponent<MeteorStrikeEffect>();

        if (!fx)
            fx = p.gameObject.AddComponent<MeteorStrikeEffect>();

        int required = Mathf.Max(
            1,
            baseAttacksRequired - (stack - 1) * reductionPerStack
        );

        int meteorDamage = baseDamage +
            (stack - 1) * damagePerStack;

        float fireDuration = baseFireDuration +
            (stack - 1) * fireDurationPerStack;

        int fireDamage = baseFireDamage +
            (stack - 1) * fireDamagePerStack;

        fx.Configure(
            required,
            meteorDamage,
            radius,
            meteorPrefab,
            fireTilePrefab,
            fireDuration,
            fireDamage,
            meteorImpactSFX
        );
    }

    private void OnValidate()
    {
        title = "Meteor Strike";
        radius = Mathf.Max(0, radius);
        baseAttacksRequired = Mathf.Max(1, baseAttacksRequired);
        baseFireDuration = Mathf.Max(0.1f, baseFireDuration);
    }
}
