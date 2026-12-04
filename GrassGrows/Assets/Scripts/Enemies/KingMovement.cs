using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KingMovement : EnemyMovement
{
    public static KingMovement Current { get; private set; }

    [Header("Cowardice")]
    [Tooltip("Distance from the player he is happy with")]
    public int safeDistance = 5;
    [Tooltip("At or below this he castles or bolts")]
    public int panicDistance = 2;
    public float crowdWeight = 1f;     // pull toward the middle of his allies
    public float fleeWeight = 1.5f;    // push away from the player
    public float edgePenalty = 0.8f;   // edges and corners are traps

    [Header("Timing")]
    public float rest = 0.9f;
    public float reactionDelay = 0.25f;
    public float moveTime = 0.45f;

    [Header("Castling")]
    public float castleCooldown = 6f;
    public float castleWindup = 0.35f;
    public float castleSlideTime = 0.15f;
    public int minRookDistance = 3;
    public int maxRookDistance = 6;
    public Color castleColor = new Color(1f, 0.85f, 0.3f);
    public GameObject castleEffect;
    public AudioClip castleSFX;

    [Header("Enrage")]
    [Range(0f, 1f)] public float enrageHealthFraction = 0.4f;
    [Tooltip("Timings are multiplied by this once enraged (lower = faster)")]
    public float enrageTimeScale = 0.65f;

    private Enemy bossEnemy;
    private float nextCastleTime;

    private static readonly Vector2Int[] Neighbours =
    {
        new Vector2Int(1, 0),  new Vector2Int(-1, 0), new Vector2Int(0, 1),  new Vector2Int(0, -1),
        new Vector2Int(1, 1),  new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    private bool Enraged =>
        bossEnemy && (float)bossEnemy.health / bossEnemy.maxHealth <= enrageHealthFraction;

    private float Scale => Enraged ? enrageTimeScale : 1f;

    protected override void OnEnable()
    {
        base.OnEnable();
        Current = this;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        if (Current == this) Current = null;
    }

    protected override void Start()
    {
        bossEnemy = GetComponent<Enemy>();
        if (root) root.SetFloat("HopSpeed", 0.3f / moveTime);
        if (BossHealthBar.Instance && bossEnemy) BossHealthBar.Instance.Track(bossEnemy);
        base.Start();
    }

    protected override IEnumerator Brain()
    {
        yield return new WaitForSeconds(Random.Range(0f, rest));

        while (true)
        {
            yield return new WaitForSeconds(rest * Scale);
            if (player.IsDead) yield break;

            int dist = Cheb(cell, player.Cell);

            // Panic: castle if a good rook is available
            if (dist <= panicDistance &&
                Time.time >= nextCastleTime &&
                TryPlanCastle(out GuardRookMovement rook, out Vector2Int step))
            {
                yield return Castle(rook, step);
                continue;
            }

            Vector2Int intent = BestStep();
            if (intent == cell) continue;

            // Reacts faster when you're close
            float delay = (dist <= panicDistance ? reactionDelay * 0.4f : reactionDelay) * Scale;
            yield return Wait(delay);
            if (player.IsDead) yield break;

            // Pushed during the delay: same one-square step from the new square
            bool shifted = waitShift != Vector2Int.zero;
            if (shifted) intent += waitShift;

            if (intent == cell) continue;

            if (intent == player.Cell || !CanEnter(intent))
            {
                if (shifted) yield return HopInPlace(moveTime);
                continue;
            }

            yield return Move(intent, moveTime * Scale);
        }
    }

    // ---------- Castling ----------

    // King moves 2 squares toward a rook, the rook hops to the square the king left behind
    private bool TryPlanCastle(out GuardRookMovement bestRook, out Vector2Int bestStep)
    {
        bestRook = null;
        bestStep = Vector2Int.zero;
        float bestGain = 0f;

        float currentSqr = (player.Cell - cell).sqrMagnitude;

        foreach (var r in GuardRookMovement.Active)
        {
            if (!r || !IsInsideBoard(r.Cell)) continue;

            Vector2Int d = r.Cell - cell;
            if (d.x != 0 && d.y != 0) continue;   // rooks castle along rows and columns

            int dist = Mathf.Abs(d.x) + Mathf.Abs(d.y);
            if (dist < minRookDistance || dist > maxRookDistance) continue;

            Vector2Int step = new Vector2Int(System.Math.Sign(d.x), System.Math.Sign(d.y));
            Vector2Int kingLanding = cell + step * 2;
            Vector2Int rookLanding = cell + step;

            if (kingLanding == player.Cell || rookLanding == player.Cell) continue;
            if (!CanEnter(kingLanding) || !CanEnter(rookLanding)) continue;

            // No walls between the king and the rook
            bool clear = true;
            for (int i = 1; i < dist; i++)
                if (board.IsBlocked(cell + step * i)) { clear = false; break; }
            if (!clear) continue;

            // Must actually get him further from the player
            float gain = (player.Cell - kingLanding).sqrMagnitude - currentSqr;
            if (gain > bestGain)
            {
                bestGain = gain;
                bestRook = r;
                bestStep = step;
            }
        }

        return bestRook != null;
    }

    private IEnumerator Castle(GuardRookMovement rook, Vector2Int step)
    {
        nextCastleTime = Time.time + castleCooldown * Scale;

        Vector2Int kingLanding = cell + step * 2;
        Vector2Int rookLanding = cell + step;

        // The rook holds still for the whole castle
        rook.ApplyStun(castleWindup + castleSlideTime + 0.1f);

        rook.root.ResetTrigger("Hop");
        rook.root.ResetTrigger("HopEnd");
        rook.root.ResetTrigger("WindUp");

        Color original = sprite ? sprite.color : Color.white;
        if (sprite) sprite.color = castleColor;

        yield return Wait(castleWindup * Scale);

        if (sprite) sprite.color = original;
        if (player.IsDead) yield break;

        // A push during the windup ruins the castle
        if (waitShift != Vector2Int.zero) yield break;

        // Squares could have been taken, or the player could have stepped onto one
        if (!rook ||
            kingLanding == player.Cell || rookLanding == player.Cell ||
            !CanEnter(kingLanding) || !CanEnter(rookLanding))
            yield break;

        if (castleEffect)
        {
            Destroy(Instantiate(castleEffect, transform.position, Quaternion.identity), 2f);
            Destroy(Instantiate(castleEffect, rook.transform.position, Quaternion.identity), 2f);
        }
        if (castleSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(castleSFX, 0.6f);

        // Rook performs its normal hop while the king slides.
        rook.CastleHopTo(rookLanding, castleSlideTime);

        yield return Slide(kingLanding, castleSlideTime);

    }
    // ---------- Positioning ----------

    // Lower is better
    private float Score(Vector2Int c)
    {
        float s = 0f;

        if (TryGetCrowdCentre(out Vector2 centre))
            s += crowdWeight * Vector2.Distance(c, centre);

        s -= fleeWeight * Mathf.Min(Cheb(c, player.Cell), safeDistance);

        int edge = Mathf.Min(
            Mathf.Min(c.x, board.size.x - 1 - c.x),
            Mathf.Min(c.y, board.size.y - 1 - c.y));
        s += edgePenalty * Mathf.Max(0, 1 - edge);

        return s;
    }

    private Vector2Int BestStep()
    {
        float best = Score(cell) - 0.05f;   // must be a real improvement, so he doesn't jitter
        var picks = new List<Vector2Int>();

        foreach (var n in Neighbours)
        {
            Vector2Int c = cell + n;
            if (c == player.Cell || !CanEnter(c)) continue;

            float s = Score(c);
            if (s < best - 0.001f) { best = s; picks.Clear(); picks.Add(c); }
            else if (Mathf.Abs(s - best) <= 0.001f && picks.Count > 0) picks.Add(c);
        }

        return picks.Count > 0 ? picks[Random.Range(0, picks.Count)] : cell;
    }

    // The middle of every other enemy that is on the board
    private bool TryGetCrowdCentre(out Vector2 centre)
    {
        centre = Vector2.zero;
        int n = 0;

        foreach (var e in All)
        {
            if (e == this || !e || !IsInsideBoard(e.Cell)) continue;
            centre += e.Cell;
            n++;
        }

        if (n == 0) return false;
        centre /= n;
        return true;
    }

    private static int Cheb(Vector2Int a, Vector2Int b)
    {
        Vector2Int d = a - b;
        return Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));
    }
}