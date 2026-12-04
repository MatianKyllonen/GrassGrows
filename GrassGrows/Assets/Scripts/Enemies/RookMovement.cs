
using System.Collections;
using UnityEngine;

public class RookMovement : EnemyMovement
{
    [Header("Movement")]
    public int range = 6;
    public float rest = 1.4f;
    public float windup = 0.6f;
    public float cellTime = 0.05f;

    protected override void Start()
    {
        RefreshHopSpeed();
        RefreshWindUpSpeed();
        base.Start();
    }

    public void RefreshHopSpeed()
    {
        if (root && cellTime > 0f)
            root.SetFloat("HopSpeed", 0.3f / cellTime);
    }

    public void RefreshWindUpSpeed()
    {
        if (root && windup > 0f)
            root.SetFloat("WindUpSpeed", 1f / windup);
    }

    protected override IEnumerator Brain()
    {
        while (true)
        {
            // Rest before deciding where to move.
            yield return new WaitForSeconds(rest);

            if (player.IsDead)
                yield break;

            Vector2Int direction = PickDirection();
            if (direction == Vector2Int.zero)
                continue;

            // Commit: direction AND distance are locked in now
            int steps = PlanSteps(direction, range);
            if (steps == 0)
                continue;

            // Telegraph the committed move.
            Color originalColor = sprite ? sprite.color : Color.white;
            if (sprite) sprite.color = Color.red;

            if (root)
                root.SetTrigger("WindUp");

            yield return new WaitForSeconds(windup);
            if (sprite) sprite.color = originalColor;

            yield return Charge(direction, steps, cellTime);
        }
    }


    private Vector2Int PickDirection()
    {
        Vector2Int difference = player.Cell - cell;

        if (difference == Vector2Int.zero)
            return Vector2Int.zero;

        // If the player is on the same row, move horizontally.
        if (difference.y == 0)
            return new Vector2Int((int)Mathf.Sign(difference.x), 0);

        // If the player is on the same column, move vertically.
        if (difference.x == 0)
            return new Vector2Int(0, (int)Mathf.Sign(difference.y));

        // Otherwise, choose the axis that brings the rook closer.
        if (Mathf.Abs(difference.x) >= Mathf.Abs(difference.y))
            return new Vector2Int((int)Mathf.Sign(difference.x), 0);

        return new Vector2Int(0, (int)Mathf.Sign(difference.y));
    }
}
