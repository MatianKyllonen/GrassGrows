
using System.Collections.Generic;
using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
    private static readonly List<EnemyArrow> activeArrows =
        new List<EnemyArrow>();

    private BoardGrid board;
    private PlayerController player;

    private Vector2Int dir, cell;
    private Vector3 targetPos;

    private int stepsLeft;
    private float speed;
    private bool ready;

    [Header("Audio")]
    public AudioClip hitPlayerSFX;
    public AudioClip impactSFX;

    private void OnEnable()
    {
        activeArrows.Add(this);
    }

    private void OnDisable()
    {
        activeArrows.Remove(this);
    }

    // Called whenever the player enters a grid cell.
    public static void CheckPlayerCell(Vector2Int playerCell)
    {
        for (int i = activeArrows.Count - 1; i >= 0; i--)
        {
            EnemyArrow arrow = activeArrows[i];

            if (!arrow || !arrow.ready)
                continue;

            if (arrow.cell == playerCell)
                arrow.HitPlayer();
        }
    }

    public void Init(
        BoardGrid board,
        PlayerController player,
        Vector2Int startCell,
        Vector2Int dir,
        int range,
        float speed)
    {
        this.board = board;
        this.player = player;
        this.dir = dir;
        this.speed = speed;

        cell = startCell;
        stepsLeft = range + 25;

        ready = true;
        Advance();
    }

    private void Advance()
    {
        Vector2Int next = cell + dir;

        if (stepsLeft <= 0 || board.IsBlocked(next))
        {
            if (AudioManager.Instance)
                AudioManager.Instance.PlaySound(
                    impactSFX, 0.2f, 0.1f);

            ready = false;
            Destroy(gameObject);
            return;
        }

        cell = next;
        stepsLeft--;

        targetPos = board.CellToWorld(
            cell, transform.position.z);
    }

    private void Update()
    {
        if (!ready)
            return;

        if (!player || player.IsDead)
        {
            ready = false;
            Destroy(gameObject);
            return;
        }

        float distanceMultiplier =
            dir.x != 0 && dir.y != 0 ? 1.41421356f : 1f;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * board.cellSize *
            distanceMultiplier * Time.deltaTime
        );

        if ((transform.position - targetPos).sqrMagnitude > 0.0001f)
            return;

        if (player.Cell == cell)
        {
            HitPlayer();
            return;
        }

        Advance();
    }

    private void HitPlayer()
    {
        if (!ready)
            return;

        bool canHit = player &&
                      !player.IsDead &&
                      !player.IsDashing &&
                      !player.IsInvincible;

        if (canHit)
        {
            player.TakeHit();

            if (AudioManager.Instance)
                AudioManager.Instance.PlaySound(
                    hitPlayerSFX, 0.55f, 0.05f);
        }

        ready = false;
        Destroy(gameObject);
    }
}
