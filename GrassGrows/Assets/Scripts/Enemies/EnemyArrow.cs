using UnityEngine;

public class EnemyArrow : MonoBehaviour
{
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

    public void Init(BoardGrid board, PlayerController player, Vector2Int startCell,
                     Vector2Int dir, int range, float speed)
    {
        this.board = board;
        this.player = player;
        this.dir = dir;
        this.speed = speed;
        cell = startCell;
        stepsLeft = range + 5;

        // Point the sprite along the diagonal
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, 0);

        ready = true;
        Advance();
    }

    private void Advance()
    {
        Vector2Int next = cell + dir;

        // Out of range, wall or board edge
        if (stepsLeft <= 0 || board.IsBlocked(next))
        {
            if (AudioManager.Instance) AudioManager.Instance.PlaySound(impactSFX, 0.2f, 0.1f);
            Destroy(gameObject);
            return;
        }

        cell = next;
        stepsLeft--;
        targetPos = board.CellToWorld(cell, transform.position.z);
    }

    private void Update()
    {
        if (!ready) return;

        if (player.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        float distanceMultiplier = dir.x != 0 && dir.y != 0
            ? 1.41421356f
            : 1f;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * board.cellSize * distanceMultiplier * Time.deltaTime
        );

        if ((transform.position - targetPos).sqrMagnitude > 0.0001f) return;

        // Arrived on a square
        if (player.Cell == cell)
        {
            bool canHit = !player.IsDead && !player.IsDashing && !player.IsInvincible;
            player.TakeHit();
            if (canHit && AudioManager.Instance) AudioManager.Instance.PlaySound(hitPlayerSFX, 0.55f, 0.05f);
            Destroy(gameObject);
            return;
        }

        Advance();
    }
}