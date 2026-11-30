
using System.Collections.Generic;
using UnityEngine;

public class WhirlwindEffect : MonoBehaviour
{
    private PlayerController player;
    private int width;
    private float extraDamage;
    private float damageMultiplier;
    private GameObject shockwave;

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

    public void Configure(
        int width,
        float extraDamage,
        float multiplier,
        GameObject shockwave)
    {
        this.width = width;
        this.extraDamage = extraDamage;
        damageMultiplier = multiplier;
        this.shockwave = shockwave;
    }

    private void OnAttack(Vector2Int center)
    {
        if (!player || width < 3)
            return;

        int left = (width - 1) / 2;

        var already = new HashSet<Collider2D>();

        for (int i = -left; i <= width - left - 1; i++)
        {
            // The normal attack handles the center square.
            if (i == 0)
                continue;

            // Vertical direction: above and below the attack square.
            Vector2Int cell = center + new Vector2Int(0, i);

            UpgradeEffectUtility.SpawnShockwave(
                player,
                cell,
                shockwave
            );

            var hits = Physics2D.OverlapBoxAll(
                player.board.CellToWorld(cell),
                Vector2.one * player.board.cellSize * 0.8f,
                0f,
                player.enemyMask
            );

            foreach (var h in hits)
            {
                if (!already.Add(h))
                    continue;

                if (!h.TryGetComponent<IDamageable>(out var d))
                    continue;

                int damage = Mathf.Max(
                    1,
                    Mathf.RoundToInt(
                        player.attackDamage *
                        damageMultiplier *
                        extraDamage
                    )
                );

                d.Hit(player.transform.position, damage);
            }
        }
    }
}
