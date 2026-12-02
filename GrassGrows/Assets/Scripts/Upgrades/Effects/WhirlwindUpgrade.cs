
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Whirlwind")]
public class WhirlwindUpgrade : Upgrade
{
    [Header("Type")]
    public WhirlwindType type = WhirlwindType.VerticalLine;

    [Header("Vertical Line")]
    public int baseWidth = 3;
    public int widthPerStack = 2;

    [Header("Orthogonal Cross")]
    [Tooltip("Starting reach in all four directions.")]
    public int baseRange = 1;

    [Tooltip("How many extra squares are added when an axis gains range.")]
    public int rangePerStack = 1;

    [Header("Damage")]
    [Range(.05f, 1f)]
    public float extraCellDamage = .5f;

    public float damagePerStack = .15f;

    [Header("Effects")]
    public GameObject shockwavePrefab;

    public override void Apply(PlayerController p, int stack)
    {
        if (!p)
            return;

        var fx = p.GetComponent<WhirlwindEffect>();

        if (!fx)
            fx = p.gameObject.AddComponent<WhirlwindEffect>();

        float multiplier = 1f + (stack - 1) * damagePerStack;

        if (type == WhirlwindType.VerticalLine)
        {
            int width = baseWidth + (stack - 1) * widthPerStack;

            fx.ConfigureVerticalLine(
                width,
                extraCellDamage,
                multiplier,
                shockwavePrefab
            );
        }
        else if (type == WhirlwindType.OrthogonalCross)
        {
            int safeStack = Mathf.Max(1, stack);

            // Horizontal increases on even stacks.
            // Vertical increases on odd stacks after the first.
            int horizontalRange = baseRange +
                (safeStack / 2) * rangePerStack;

            int verticalRange = baseRange +
                ((safeStack - 1) / 2) * rangePerStack;

            fx.ConfigureOrthogonalCross(
                horizontalRange,
                verticalRange,
                extraCellDamage,
                multiplier,
                shockwavePrefab
            );
        }
    }

    private void OnValidate()
    {
    }
}
