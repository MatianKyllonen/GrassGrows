
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardRookMovement : EnemyMovement
{
    public static readonly List<GuardRookMovement> Active = new List<GuardRookMovement>();

    [Header("Guarding")]
    [Tooltip("How far from the king, on the player's side, the rook holds")]
    public int guardDistance = 2;

    [Tooltip("The rook charges when the player is this close to the king")]
    public int threatDistance = 3;

    [Header("Charge")]
    public int range = 4;
    public float windup = 0.5f;
    public float cellTime = 0.05f;

    [Header("Timing")]
    public float rest = 0.8f;
    public float reactionDelay = 0.2f;
    public float moveTime = 0.2f;

    private static readonly Vector2Int[] Dirs =
        { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };

    protected override void OnEnable()
    {
        base.OnEnable();
        Active.Add(this);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        Active.Remove(this);
    }

    protected override void Start()
    {
        RefreshHopSpeed();
        RefreshWindUpSpeed();
        base.Start();
    }

    public void RefreshHopSpeed()
    {
        if (root && moveTime > 0f)
            root.SetFloat("HopSpeed", 0.3f / moveTime);
    }

    public void RefreshWindUpSpeed()
    {
        if (root && windup > 0f)
            root.SetFloat("WindUpSpeed", 1f / windup);
    }

    private void SetHop(float duration)
    {
        if (root && duration > 0f)
            root.SetFloat("HopSpeed", 0.3f / duration);
    }

    public void CastleHopTo(Vector2Int destination, float duration)
    {
        StartCoroutine(CastleHopRoutine(destination, duration));
    }

    private IEnumerator CastleHopRoutine(Vector2Int destination, float duration)
    {
        SetHop(duration);                    // fast hop, castling only
        yield return Move(destination, duration);
        RefreshHopSpeed();                   // back to the normal hop
    }

    protected override IEnumerator Brain()
    {
        yield return new WaitForSeconds(Random.Range(0f, rest));

        while (true)
        {
            yield return new WaitForSeconds(rest);

            if (player.IsDead)
                yield break;

            KingMovement king = KingMovement.Current;

            bool threatened = king == null ||
                Cheb(king.Cell, player.Cell) <= threatDistance;

            // Charge when the player threatens the king and is lined up.
            if (threatened && TryPlanCharge(out Vector2Int dir, out int steps))
            {
                Color chargeOriginal = sprite ? sprite.color : Color.white;

                if (sprite)
                    sprite.color = Color.red;

                if (root)
                    root.SetTrigger("WindUp");

                yield return Wait(windup);

                if (sprite)
                    sprite.color = chargeOriginal;

                if (player.IsDead)
                    yield break;

                SetHop(cellTime);
                yield return Charge(dir, steps, cellTime);

                continue;
            }

            // Otherwise hold the guard square.
            Vector2Int target = king ? GuardCell(king) : player.Cell;
            Vector2Int intent = StepToward(target);

            if (intent == cell)
                continue;

            yield return Wait(reactionDelay);

            if (player.IsDead)
                yield break;

            bool shifted = waitShift != Vector2Int.zero;

            if (shifted)
                intent += waitShift;

            if (intent == cell)
                continue;

            if (intent == player.Cell || !CanEnter(intent))
            {
                SetHop(moveTime);

                if (shifted)
                    yield return HopInPlace(moveTime);

                continue;
            }

            // WindUp before every normal move.
            Color moveOriginal = sprite ? sprite.color : Color.white;

            if (sprite)
                sprite.color = Color.red;

            if (root)
                root.SetTrigger("WindUp");

            yield return Wait(windup);

            if (sprite)
                sprite.color = moveOriginal;

            if (player.IsDead)
                yield break;

            // Perform a normal hop, just like regular rook movement.
            SetHop(moveTime);
            yield return Move(intent, moveTime);
        }
    }

    private Vector2Int GuardCell(KingMovement king)
    {
        Vector2Int d = player.Cell - king.Cell;

        Vector2Int axis;

        if (d == Vector2Int.zero)
            axis = Vector2Int.left;
        else if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
            axis = new Vector2Int(System.Math.Sign(d.x), 0);
        else
            axis = new Vector2Int(0, System.Math.Sign(d.y));

        Vector2Int target = king.Cell + axis * guardDistance;

        if (Active.Count > 1)
        {
            int side = Active.IndexOf(this) % 2 == 0 ? 1 : -1;

            target += new Vector2Int(
                axis.y != 0 ? side : 0,
                axis.x != 0 ? side : 0
            );
        }

        target.x = Mathf.Clamp(target.x, 0, board.size.x - 1);
        target.y = Mathf.Clamp(target.y, 0, board.size.y - 1);

        return target;
    }

    private Vector2Int StepToward(Vector2Int target)
    {
        Vector2Int best = cell;
        int bestDist = Manhattan(cell, target);

        foreach (var d in Dirs)
        {
            Vector2Int c = cell + d;

            if (c == player.Cell || !CanEnter(c))
                continue;

            int m = Manhattan(c, target);

            if (m < bestDist)
            {
                bestDist = m;
                best = c;
            }
        }

        return best;
    }

    private bool TryPlanCharge(out Vector2Int dir, out int steps)
    {
        dir = Vector2Int.zero;
        steps = 0;

        Vector2Int d = player.Cell - cell;

        if (d == Vector2Int.zero || (d.x != 0 && d.y != 0))
            return false;

        if (Mathf.Abs(d.x) + Mathf.Abs(d.y) > range)
            return false;

        dir = new Vector2Int(
            System.Math.Sign(d.x),
            System.Math.Sign(d.y)
        );

        steps = PlanSteps(dir, range);

        return steps > 0;
    }

    private static int Manhattan(Vector2Int a, Vector2Int b) =>
        Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

    private static int Cheb(Vector2Int a, Vector2Int b)
    {
        Vector2Int d = a - b;

        return Mathf.Max(
            Mathf.Abs(d.x),
            Mathf.Abs(d.y)
        );
    }
}
