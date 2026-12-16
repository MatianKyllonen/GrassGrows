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

    // Enemies already given statuses during the CURRENT dash.
    // Cleared once per dash (not per square), so an enemy can never be hit twice by one dash.
    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (!player)
            return;

        player.onDashed += OnDashStarted;
        player.onDashCellPassed += OnCellPassed;
    }

    private void OnDisable()
    {
        if (!player)
            return;

        player.onDashed -= OnDashStarted;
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

    private void OnDashStarted(Vector2Int from, Vector2Int to)
    {
        hitEnemies.Clear();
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

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent<Enemy>(out Enemy enemy))
                continue;

            // Dead enemies (killed by this dash) get nothing; each enemy only once per dash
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