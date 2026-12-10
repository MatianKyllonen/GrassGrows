using UnityEngine;
public static class UpgradeEffectUtility
{
    public static void DamageCell(PlayerController player, Vector2Int cell, int damage, bool knockback = false)
    {
        if (!player || !player.board) return;
        var hits = Physics2D.OverlapBoxAll(player.board.CellToWorld(cell),
            Vector2.one * player.board.cellSize * 0.8f, 0f, player.enemyMask);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IDamageable>(out var target))
                target.Hit(player.transform.position, Mathf.Max(1, damage));
            if (knockback && hit.TryGetComponent<IKnockbackable>(out var k))
                k.Knockback(Vector2Int.right, 1);
        }
    }

    public static void DamageArea(PlayerController player, Vector2Int center, int radius, int damage)
    {
        if (!player || !player.board) return;
        for (int x = -radius; x <= radius; x++)
            for (int y = -radius; y <= radius; y++)
                DamageCell(player, center + new Vector2Int(x, y), damage);
    }


    public static void SpawnShockwave(
        PlayerController player,
        Vector2Int cell,
        GameObject prefab)
    {
        if (!player || !player.board || !prefab)
            return;

        Quaternion rotation = Quaternion.identity;

        GameObject fx = Object.Instantiate(
            prefab,
            player.board.CellToWorld(cell),
            rotation
        );

        SpriteRenderer sprite = player.GetComponentInChildren<SpriteRenderer>();

        if (sprite && sprite.flipX)
        {
            Vector3 scale = fx.transform.localScale;
            scale.x *= -1f;
            fx.transform.localScale = scale;
        }

        Object.Destroy(fx, 1f);
    }


    public static void SpawnFireTile(PlayerController player, FireTile prefab, Vector2Int cell, float duration, int damage)
    {
        if (!player || !player.board || !prefab) return;
        if (FireTile.TryGetAt(cell, out var existing))
        {
            existing.Refresh(duration, damage, player.enemyMask, player.board.cellSize);
            return;
        }
        Vector3 pos = player.board.CellToWorld(cell, prefab.transform.position.z);
        var tile = Object.Instantiate(prefab, pos, Quaternion.identity);
        tile.Init(duration, damage, player.enemyMask, player.board.cellSize, cell);
    }
}
