
using System.Collections.Generic;
using UnityEngine;

public class ForkEffect : MonoBehaviour
{
    private PlayerController player;
    private float multiplier = 1.5f;

    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (!player)
            player = GetComponent<PlayerController>();

        if (!player) return;

        player.onDashed += OnDashed;
        player.onDashCellPassed += OnDashCellPassed;
        player.onDashEnded += OnDashEnded;
    }

    private void OnDisable()
    {
        if (player)
        {
            player.onDashed -= OnDashed;
            player.onDashCellPassed -= OnDashCellPassed;
            player.onDashEnded -= OnDashEnded;
        }

        hitEnemies.Clear();
        DamageModifiers.Remove(this);
    }

    public void Configure(float multiplier)
    {
        this.multiplier = multiplier;
    }

    private void OnDashed(Vector2Int from, Vector2Int to)
    {
        // Start collecting enemies for this dash.
        hitEnemies.Clear();
    }

    private void OnDashCellPassed(Vector2Int cell)
    {
        var hits = Physics2D.OverlapBoxAll(
            player.board.CellToWorld(cell),
            Vector2.one * player.board.cellSize * 0.8f,
            0f,
            player.enemyMask
        );

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<Enemy>(out var enemy))
            {
                if (enemy && !enemy.IsDead)
                    hitEnemies.Add(enemy);
            }
        }
    }

    private void OnDashEnded(Vector2Int cell)
    {
        // Only activate Fork if at least two different enemies were hit.
        if (hitEnemies.Count >= 2)
        {
            int bonusDamage = Mathf.CeilToInt(
                player.dashDamage * (multiplier - 1f)
            );

            if (bonusDamage > 0)
            {
                foreach (var enemy in hitEnemies)
                {
                    if (enemy && !enemy.IsDead)
                    {
                        Debug.Log("Bonus: " + bonusDamage);
                        enemy.Hit(
                            player.transform.position,
                            bonusDamage
                        );
                    }
                }
            }
        }

        hitEnemies.Clear();
        DamageModifiers.Remove(this);
    }
}
