
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NecromancerMovement : EnemyMovement
{
    [Header("Range")]
    [Tooltip("Distance at which the Necromancer prefers to stay.")]
    public int preferredDistance = 5;

    [Tooltip("If the player gets closer than this, the Necromancer only spawns zombies.")]
    public int minDistance = 3;

    [Tooltip("Maximum distance at which the Necromancer can target the player.")]
    public int maxRange = 8;

    [Header("Movement")]
    public float rest = 1.0f;
    public float reactionDelay = 0.3f;
    public float moveTime = 0.2f;

    [Header("Zombie")]
    public GameObject zombiePrefab;
    public float spawnWindup = 0.4f;
    public float spawnRecovery = 0.5f;
    public float spawnCooldown = 5f;
    public AudioClip spawnSFX;

    [Header("Homing Projectile")]
    public NecromancerProjectile projectilePrefab;
    public float projectileSpeed = 5f;
    public int projectileDamage = 1;
    public float projectileWindup = 0.7f;
    public float projectileRecovery = 0.5f;
    public AudioClip projectileSFX;

    [Header("Visuals")]
    public Color actionColor = Color.red;

    private bool nextActionIsSpawn = true;

    private static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };

    protected override void Start()
    {
        RefreshHopSpeed();
        base.Start();
    }

    public void RefreshHopSpeed()
    {
        if (root && moveTime > 0f)
            root.SetFloat("HopSpeed", 0.3f / moveTime);
    }

    protected override IEnumerator Brain()
    {
        while (true)
        {
            yield return new WaitForSeconds(rest);

            if (player.IsDead)
                yield break;

            // First, choose a position that maintains distance.
            Vector2Int step = BestStep();

            if (step != cell)
            {
                Vector2Int intent = step;

                // Give the player a chance to react.
                yield return Wait(reactionDelay);

                if (player.IsDead)
                    yield break;

                // Account for knockback displacement during the delay.
                if (waitShift != Vector2Int.zero)
                    intent += waitShift;

                if (intent != cell &&
                    intent != player.Cell &&
                    CanEnter(intent))
                {
                    yield return Move(intent, moveTime);
                }
                else
                {
                    // Recalculate if the original destination is no longer valid.
                    step = BestStep();

                    if (step != cell && step != player.Cell && CanEnter(step))
                        yield return Move(step, moveTime);
                }
            }

            if (player.IsDead)
                yield break;

            // Then perform an action.
            int distance = Cheb(cell, player.Cell);

            if (distance < minDistance)
            {
                // Player is too close: always spawn zombies.
                yield return SpawnZombie();
            }
            else
            {
                // At normal range, alternate between abilities.
                if (nextActionIsSpawn)
                {
                    yield return SpawnZombie();
                }
                else
                {
                    yield return FireProjectile();
                }

                nextActionIsSpawn = !nextActionIsSpawn;
            }
        }
    }

    // ---------- Positioning ----------

    private Vector2Int BestStep()
    {
        float currentScore = Score(cell);
        float bestScore = currentScore - 0.01f;

        List<Vector2Int> picks = new List<Vector2Int>();

        foreach (var n in Neighbours)
        {
            Vector2Int c = cell + n;

            if (c == player.Cell || !CanEnter(c))
                continue;

            float score = Score(c);

            if (score < bestScore - 0.001f)
            {
                bestScore = score;
                picks.Clear();
                picks.Add(c);
            }
            else if (Mathf.Abs(score - bestScore) <= 0.001f)
            {
                picks.Add(c);
            }
        }

        return picks.Count > 0
            ? picks[Random.Range(0, picks.Count)]
            : cell;
    }

    private float Score(Vector2Int c)
    {
        int distance = Cheb(c, player.Cell);

        // Prefer staying at the preferred distance.
        float score = Mathf.Abs(distance - preferredDistance);

        // Strongly discourage getting too close.
        if (distance < minDistance)
            score += (minDistance - distance) * 3f;

        // Avoid getting outside projectile range.
        if (distance > maxRange)
            score += (distance - maxRange) * 1.5f;

        return score;
    }

    private static int Cheb(Vector2Int a, Vector2Int b)
    {
        Vector2Int d = a - b;

        return Mathf.Max(
            Mathf.Abs(d.x),
            Mathf.Abs(d.y)
        );
    }

    // ---------- Zombie Spawning ----------

    private IEnumerator SpawnZombie()
    {
        FacePlayer();

        Color original = sprite ? sprite.color : Color.white;

        if (sprite)
            sprite.color = actionColor;

        yield return Wait(spawnWindup);

        if (sprite)
            sprite.color = original;

        if (player.IsDead)
            yield break;

        TrySpawnZombie();

        if (spawnSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(spawnSFX, 0.5f);

        yield return Wait(spawnRecovery);
    }

    private void TrySpawnZombie()
    {
        if (!zombiePrefab)
            return;

        List<Vector2Int> validCells = new List<Vector2Int>();

        foreach (var n in Neighbours)
        {
            Vector2Int c = cell + n;

            if (c == player.Cell || !CanEnter(c))
                continue;

            validCells.Add(c);
        }

        if (validCells.Count == 0)
            return;

        // Prefer spawning zombies closer to the player.
        validCells.Sort((a, b) =>
            Cheb(a, player.Cell).CompareTo(
                Cheb(b, player.Cell)
            )
        );

        // Randomize between equally good positions.
        int bestDistance = Cheb(validCells[0], player.Cell);
        List<Vector2Int> bestCells = new List<Vector2Int>();

        foreach (var c in validCells)
        {
            if (Cheb(c, player.Cell) != bestDistance)
                break;

            bestCells.Add(c);
        }

        Vector2Int spawnCell =
            bestCells[Random.Range(0, bestCells.Count)];

        Vector3 position = board.CellToWorld(
            spawnCell,
            zombiePrefab.transform.position.z
        );

        Instantiate(
            zombiePrefab,
            position,
            Quaternion.identity
        );
    }

    // ---------- Homing Projectile ----------

    private IEnumerator FireProjectile()
    {
        if (!projectilePrefab)
            yield break;

        FacePlayer();

        Color original = sprite ? sprite.color : Color.white;

        if (sprite)
            sprite.color = actionColor;

        yield return Wait(projectileWindup);

        if (sprite)
            sprite.color = original;

        if (player.IsDead)
            yield break;

        Vector3 spawnPosition = transform.position;

        spawnPosition.z = projectilePrefab.transform.position.z;

        NecromancerProjectile projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        projectile.Init(
            player,
            projectileSpeed,
            projectileDamage
        );

        if (projectileSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(projectileSFX, 0.5f);

        yield return Wait(projectileRecovery);
    }
}
