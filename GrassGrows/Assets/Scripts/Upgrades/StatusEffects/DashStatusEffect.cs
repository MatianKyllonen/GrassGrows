
using System.Collections.Generic;
using UnityEngine;

public class DashStatusEffect : MonoBehaviour
{
    private PlayerController player;

    private bool applyBleed;
    private int bleedStacks = 1;
    private AudioClip bleedSFX;

    private bool applyPoison;
    private AudioClip poisonSFX;

    private bool applyFrost;
    private float frostBuildup;
    private AudioClip frostBuildSFX;
    private AudioClip freezeSFX;

    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player)
            player.onDashCellPassed += OnCellPassed;
    }

    private void OnDisable()
    {
        if (player)
            player.onDashCellPassed -= OnCellPassed;
    }

    public static DashStatusEffect GetOrAdd(PlayerController p)
    {
        if (!p.TryGetComponent(out DashStatusEffect fx))
            fx = p.gameObject.AddComponent<DashStatusEffect>();

        return fx;
    }

    public void ConfigureBleed(int stacks, AudioClip sfx)
    {
        applyBleed = true;
        bleedStacks = Mathf.Max(1, stacks);
        bleedSFX = sfx;
    }

    public void ConfigurePoison(AudioClip sfx)
    {
        applyPoison = true;
        poisonSFX = sfx;
    }

    public void ConfigureFrost(
        float buildup,
        AudioClip buildupSFX,
        AudioClip onFreezeSFX)
    {
        applyFrost = true;
        frostBuildup = Mathf.Max(0f, buildup);
        frostBuildSFX = buildupSFX;
        freezeSFX = onFreezeSFX;
    }

    private void OnCellPassed(Vector2Int cell)
    {
        if (!player)
            return;

        Vector3 position = player.board.CellToWorld(cell);

        Vector2 size = Vector2.one *
                       player.board.cellSize * 0.8f;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            position,
            size,
            0f,
            player.enemyMask
        );

        hitEnemies.Clear();

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent<Enemy>(out Enemy enemy))
                continue;

            if (!enemy || enemy.IsDead || !hitEnemies.Add(enemy))
                continue;

            ApplyStatuses(enemy);
        }
    }

    private void ApplyStatuses(Enemy enemy)
    {
        EnemyStatus status = EnemyStatus.Of(enemy);

        if (applyBleed)
            status.ApplyBleed(bleedSFX, bleedStacks);

        if (applyPoison)
            status.ApplyPoison(poisonSFX);

        if (applyFrost)
        {
            status.AddFrost(
                frostBuildup,
                frostBuildSFX,
                freezeSFX
            );
        }
    }
}
