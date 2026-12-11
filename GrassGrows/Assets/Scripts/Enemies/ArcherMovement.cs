
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArcherMovement : EnemyMovement
{
    [Header("Range")]
    [Tooltip("Furthest it will shoot from, in squares")]
    public int maxRange = 6;
    [Tooltip("Closer than this and it backs off instead of shooting")]
    public int minDistance = 3;
    [Tooltip("Distance it tries to hold")]
    public int preferredDistance = 4;

    [Header("Shooting Directions")]
    public bool allowDiagonalShots = true;
    public bool allowOrthogonalShots = false;

    [Header("Movement")]
    public int maxStepsBeforeShooting = 3;

    private int stepsTaken = 0;

    [Header("Timing")]
    public float rest = 1.0f;
    public float windup = 0.7f;
    public float recovery = 0.4f;
    public float reactionDelay = 0.3f;
    public float moveTime = 0.2f;

    [Header("Arrow")]
    public EnemyArrow arrowPrefab;
    public float arrowSpeed = 12f;
    public GameObject pathMarker;
    public AudioClip shootSFX;

    private static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0),
        new Vector2Int(0, 1), new Vector2Int(0, -1),
        new Vector2Int(1, 1), new Vector2Int(1, -1),
        new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    protected override void Start()
    {
        RefreshHopSpeed();
        base.Start();
    }

    public void RefreshHopSpeed()
    {
        if (root) root.SetFloat("HopSpeed", 0.3f / moveTime);
    }

    protected override IEnumerator Brain()
    {
        yield return new WaitForSeconds(Random.Range(0f, rest));

        while (true)
        {
            yield return new WaitForSeconds(rest);

            if (player.IsDead)
                yield break;

            int dist = Cheb(cell, player.Cell);
            bool canShoot = TryGetShot(out Vector2Int shotDir);
            Vector2Int step = BestStep();

            bool forcedShot = stepsTaken >= maxStepsBeforeShooting;

            // Shoot if lined up, or if forced to shoot.
            if ((canShoot && dist >= minDistance) || forcedShot)
            {
                if (!canShoot)
                    shotDir = GetDirectionToPlayer();

                if (shotDir != Vector2Int.zero && DirAllowed(shotDir))
                {
                    yield return Shoot(shotDir);
                    stepsTaken = 0;
                    continue;
                }
            }

            // If no improving position exists, choose any valid neighboring cell.
            if (step == cell)
                step = RandomValidStep();

            if (step == cell)
            {
                // No valid neighboring cells exist.
                // Wait for the next turn rather than attempting an invalid move.
                continue;
            }

            Vector2Int intent = step;

            yield return Wait(reactionDelay);

            if (player.IsDead)
                yield break;

            bool shifted = waitShift != Vector2Int.zero;

            if (shifted)
                intent += waitShift;

            if (intent == cell)
                intent = RandomValidStep();

            if (intent == cell || intent == player.Cell || !CanEnter(intent))
            {
                // The original target may have become blocked during the reaction delay.
                // Try another neighboring cell.
                intent = RandomValidStep();

                if (intent == cell || intent == player.Cell || !CanEnter(intent))
                    continue;
            }

            yield return Move(intent, moveTime);

            stepsTaken++;
        }
    }

    private Vector2Int RandomValidStep()
    {
        List<Vector2Int> valid = new List<Vector2Int>();

        foreach (var n in Neighbours)
        {
            Vector2Int c = cell + n;

            if (c == player.Cell || !CanEnter(c))
                continue;

            valid.Add(c);
        }

        if (valid.Count == 0)
            return cell;

        return valid[Random.Range(0, valid.Count)];
    }

    // ---------- Shooting ----------

    private IEnumerator Shoot(Vector2Int dir)
    {
        if (!DirAllowed(dir))
            yield break;

        FacePlayer();

        Color original = sprite ? sprite.color : Color.white;

        if (sprite)
            sprite.color = Color.red;

        var markers = new List<GameObject>();

        if (pathMarker)
        {
            Vector2Int c = cell;

            for (int i = 0; i < maxRange; i++)
            {
                c += dir;

                if (board.IsBlocked(c))
                    break;

                markers.Add(Instantiate(
                    pathMarker,
                    board.CellToWorld(c, transform.position.z),
                    Quaternion.identity
                ));
            }
        }

        yield return Wait(windup);

        foreach (var m in markers)
            if (m) Destroy(m);

        if (sprite)
            sprite.color = original;

        if (player.IsDead)
            yield break;

        if (arrowPrefab)
        {
            var arrow = Instantiate(
                arrowPrefab,
                board.CellToWorld(cell, arrowPrefab.transform.position.z),
                Quaternion.identity
            );

            arrow.Init(board, player, cell, dir, maxRange, arrowSpeed);
        }

        if (shootSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(shootSFX, 0.5f);

        yield return Wait(recovery);
    }

    private Vector2Int GetDirectionToPlayer()
    {
        Vector2Int d = player.Cell - cell;

        if (allowDiagonalShots && allowOrthogonalShots)
        {
            return new Vector2Int(
                (int)Mathf.Sign(d.x),
                (int)Mathf.Sign(d.y)
            );
        }

        if (allowDiagonalShots)
        {
            int sign = Mathf.Abs(d.x) >= Mathf.Abs(d.y)
                ? (int)Mathf.Sign(d.x)
                : (int)Mathf.Sign(d.y);

            return new Vector2Int(sign, sign);
        }

        if (allowOrthogonalShots)
        {
            if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
                return new Vector2Int((int)Mathf.Sign(d.x), 0);

            return new Vector2Int(0, (int)Mathf.Sign(d.y));
        }

        return Vector2Int.zero;
    }

    private bool TryGetShot(out Vector2Int dir)
    {
        dir = Vector2Int.zero;

        Vector2Int d = player.Cell - cell;

        if (d == Vector2Int.zero)
            return false;

        bool diagonal = d.x != 0 && Mathf.Abs(d.x) == Mathf.Abs(d.y);
        bool orthogonal = (d.x == 0) != (d.y == 0);

        if (!diagonal && !orthogonal)
            return false;

        Vector2Int candidate = new Vector2Int(
            (int)Mathf.Sign(d.x),
            (int)Mathf.Sign(d.y)
        );

        if (!DirAllowed(candidate))
            return false;

        int dist = Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));

        if (dist > maxRange || !LineClear(cell, candidate, dist))
            return false;

        dir = candidate;
        return true;
    }

    // ---------- Positioning ----------

    private float Score(Vector2Int c)
    {
        Vector2Int d = player.Cell - c;

        int dist = Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));

        float s = Mathf.Abs(dist - preferredDistance);

        if (dist < minDistance)
            s += 3f;

        if (dist > maxRange)
            s += 2f;

        if (dist >= minDistance && HasShotFrom(c))
            s -= 2f;
        else
            s += 0.6f * AlignmentOffset(d);

        return s;
    }

    private Vector2Int BestStep()
    {
        float current = Score(cell);
        float best = current - 0.01f;

        var picks = new List<Vector2Int>();

        foreach (var n in Neighbours)
        {
            Vector2Int c = cell + n;

            if (c == player.Cell || !CanEnter(c))
                continue;

            float s = Score(c);

            if (s < best - 0.001f)
            {
                best = s;
                picks.Clear();
                picks.Add(c);
            }
            else if (Mathf.Abs(s - best) <= 0.001f && picks.Count > 0)
            {
                picks.Add(c);
            }
        }

        return picks.Count > 0
            ? picks[Random.Range(0, picks.Count)]
            : cell;
    }

    private static int Cheb(Vector2Int a, Vector2Int b)
    {
        Vector2Int d = a - b;

        return Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));
    }

    private static readonly Vector2Int[] OrthDirs =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };

    private static readonly Vector2Int[] DiagDirs =
    {
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };

    private bool DirAllowed(Vector2Int d)
    {
        if (d == Vector2Int.zero)
            return false;

        bool diagonal = d.x != 0 && d.y != 0;

        return diagonal ? allowDiagonalShots : allowOrthogonalShots;
    }

    private bool LineClear(Vector2Int from, Vector2Int dir, int dist)
    {
        for (int i = 1; i < dist; i++)
        {
            if (board.IsBlocked(from + dir * i))
                return false;
        }

        return true;
    }

    private bool HasShotFrom(Vector2Int c)
    {
        Vector2Int d = player.Cell - c;

        if (d == Vector2Int.zero)
            return false;

        bool diagonal = d.x != 0 && Mathf.Abs(d.x) == Mathf.Abs(d.y);
        bool orthogonal = (d.x == 0) != (d.y == 0);

        if (!diagonal && !orthogonal)
            return false;

        Vector2Int dir = new Vector2Int(
            (int)Mathf.Sign(d.x),
            (int)Mathf.Sign(d.y)
        );

        if (!DirAllowed(dir))
            return false;

        int dist = Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));

        if (dist > maxRange)
            return false;

        return LineClear(c, dir, dist);
    }

    private float AlignmentOffset(Vector2Int d)
    {
        int ax = Mathf.Abs(d.x);
        int ay = Mathf.Abs(d.y);

        float best = float.MaxValue;

        if (allowOrthogonalShots)
            best = Mathf.Min(best, Mathf.Min(ax, ay));

        if (allowDiagonalShots)
            best = Mathf.Min(best, Mathf.Abs(ax - ay));

        return best == float.MaxValue ? 0f : best;
    }
}
