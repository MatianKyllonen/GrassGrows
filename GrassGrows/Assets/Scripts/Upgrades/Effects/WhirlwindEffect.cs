
using System.Collections.Generic;
using UnityEngine;

public enum WhirlwindType
{
    VerticalLine,
    OrthogonalCross
}

public class WhirlwindEffect : MonoBehaviour
{
    private PlayerController player;

    // Vertical line settings
    private bool verticalLineEnabled;
    private int width;
    private float verticalExtraDamage;
    private float verticalDamageMultiplier;
    private GameObject verticalShockwave;

    // Orthogonal cross settings
    private bool orthogonalCrossEnabled;
    private int horizontalRange;
    private int verticalRange;
    private float crossExtraDamage;
    private float crossDamageMultiplier;
    private GameObject crossShockwave;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player)
            player.onAttackCellHit += OnAttack;
    }

    private void OnDisable()
    {
        if (player)
            player.onAttackCellHit -= OnAttack;
    }

    // Configure ONLY the vertical line.
    // Does not modify the orthogonal cross.
    public void ConfigureVerticalLine(
        int width,
        float extraDamage,
        float multiplier,
        GameObject shockwave)
    {
        verticalLineEnabled = true;

        this.width = width;
        verticalExtraDamage = extraDamage;
        verticalDamageMultiplier = multiplier;
        verticalShockwave = shockwave;
    }

    // Configure ONLY the orthogonal cross.
    // Does not modify the vertical line.
    public void ConfigureOrthogonalCross(
        int horizontalRange,
        int verticalRange,
        float extraDamage,
        float multiplier,
        GameObject shockwave)
    {
        orthogonalCrossEnabled = true;

        this.horizontalRange = horizontalRange;
        this.verticalRange = verticalRange;

        crossExtraDamage = extraDamage;
        crossDamageMultiplier = multiplier;
        crossShockwave = shockwave;
    }

    private void OnAttack(Vector2Int attackCell)
    {
        if (!player || !player.board)
            return;

        // Shared sets prevent overlapping effects from hitting
        // the same cell or enemy more than once.
        HashSet<Vector2Int> processedCells = new HashSet<Vector2Int>();
        HashSet<Collider2D> alreadyDamaged = new HashSet<Collider2D>();

        if (verticalLineEnabled)
        {
            SpawnVerticalLine(
                attackCell,
                processedCells,
                alreadyDamaged
            );
        }

        if (orthogonalCrossEnabled)
        {
            SpawnOrthogonalCross(
                attackCell,
                processedCells,
                alreadyDamaged
            );
        }
    }

    // --------------------------------------------------
    // VERTICAL LINE
    // --------------------------------------------------

    private void SpawnVerticalLine(
        Vector2Int center,
        HashSet<Vector2Int> processedCells,
        HashSet<Collider2D> alreadyDamaged)
    {
        if (width < 3)
            return;

        int left = (width - 1) / 2;

        for (int i = -left; i <= width - left - 1; i++)
        {
            // Normal attack square is handled by the player.
            if (i == 0)
                continue;

            Vector2Int cell = center + new Vector2Int(0, i);

            HitExtraCell(
                cell,
                verticalExtraDamage,
                verticalDamageMultiplier,
                verticalShockwave,
                processedCells,
                alreadyDamaged
            );
        }
    }

    // --------------------------------------------------
    // ORTHOGONAL CROSS
    // --------------------------------------------------

    private void SpawnOrthogonalCross(
        Vector2Int attackCell,
        HashSet<Vector2Int> processedCells,
        HashSet<Collider2D> alreadyDamaged)
    {
        Vector2Int origin = player.Cell;

        // Horizontal line
        for (int i = 1; i <= horizontalRange; i++)
        {
            HitCrossCell(
                origin + Vector2Int.left * i,
                attackCell,
                processedCells,
                alreadyDamaged
            );

            HitCrossCell(
                origin + Vector2Int.right * i,
                attackCell,
                processedCells,
                alreadyDamaged
            );
        }

        // Vertical line
        for (int i = 1; i <= verticalRange; i++)
        {
            HitCrossCell(
                origin + Vector2Int.up * i,
                attackCell,
                processedCells,
                alreadyDamaged
            );

            HitCrossCell(
                origin + Vector2Int.down * i,
                attackCell,
                processedCells,
                alreadyDamaged
            );
        }
    }

    private void HitCrossCell(
        Vector2Int cell,
        Vector2Int attackCell,
        HashSet<Vector2Int> processedCells,
        HashSet<Collider2D> alreadyDamaged)
    {
        // Never hit the square already handled by the normal attack.
        if (cell == attackCell)
            return;

        HitExtraCell(
            cell,
            crossExtraDamage,
            crossDamageMultiplier,
            crossShockwave,
            processedCells,
            alreadyDamaged
        );
    }

    // --------------------------------------------------
    // DAMAGE AND EFFECTS
    // --------------------------------------------------

    private void HitExtraCell(
        Vector2Int cell,
        float extraDamage,
        float damageMultiplier,
        GameObject shockwave,
        HashSet<Vector2Int> processedCells,
        HashSet<Collider2D> alreadyDamaged)
    {
        // Prevent overlapping Whirlwind effects from spawning
        // multiple shockwaves on the same cell.
        if (!processedCells.Add(cell))
            return;

        UpgradeEffectUtility.SpawnShockwave(
            player,
            cell,
            shockwave
        );

        var hits = Physics2D.OverlapBoxAll(player.board.CellToWorld(cell), Vector2.one * player.board.cellSize * 0.8f, 0f, player.enemyMask);

        foreach (var h in hits)
        {
            if (!alreadyDamaged.Add(h))
                continue;

            if (!h.TryGetComponent<IDamageable>(out var d))
                continue;

            int damage = Mathf.Max(1, Mathf.RoundToInt(player.attackDamage * damageMultiplier * extraDamage));

            d.Hit(player.transform.position, damage);
        }
    }
}
