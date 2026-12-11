
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Tooltip("Squares per second")]
    public float speed = 14f;

    [Tooltip("Seconds to fade out when projectile ends")]
    public float fadeDuration = 0.12f;

    private BoardGrid board;
    private LayerMask mask;
    private Vector2Int dir, cell;
    private Vector3 targetPos;
    private Vector3 visualOffset;
    private int stepsLeft, arrivals, damage, pierceLeft;

    private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

    private bool ready;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Init(BoardGrid board, LayerMask mask, Vector2Int startCell, Vector2Int dir,
                     int range, int damage, int pierce, float tileOffset = 0.5f)
    {
        this.board = board;
        this.mask = mask;
        this.dir = dir;
        this.damage = damage;
        pierceLeft = pierce;
        cell = startCell;

        stepsLeft = range + 1;

        visualOffset = (Vector3)((Vector2)dir).normalized * (tileOffset * board.cellSize);

        transform.position = board.CellToWorld(startCell, transform.position.z) + visualOffset;

        // Sprite is drawn facing right
        var s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (dir.x < 0 ? -1f : 1f);
        transform.localScale = s;

        ready = true;
        Advance();
    }

    private void Advance()
    {
        Vector2Int next = cell + dir;

        if (stepsLeft <= 0 || board.IsBlocked(next))
        {
            StartFadeOut();
            return;
        }

        cell = next;
        stepsLeft--;

        targetPos = board.CellToWorld(cell, transform.position.z) + visualOffset;
    }

    private void Update()
    {
        if (!ready) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * board.cellSize * Time.deltaTime
        );

        if ((transform.position - targetPos).sqrMagnitude > 0.0001f)
            return;

        // Arrived on a square
        arrivals++;

        if (arrivals > 1 && HitCell())
        {
            StartFadeOut();
            return;
        }

        Advance();
    }

    private void StartFadeOut()
    {
        if (!ready) return;

        ready = false;
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeOutRoutine()
    {
        if (spriteRenderer != null && fadeDuration > 0f)
        {
            Color startColor = spriteRenderer.color;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;

                float alpha = Mathf.Lerp(
                    startColor.a,
                    0f,
                    elapsed / fadeDuration
                );

                spriteRenderer.color = new Color(
                    startColor.r,
                    startColor.g,
                    startColor.b,
                    alpha
                );

                yield return null;
            }
        }

        Destroy(gameObject);
    }

    // Returns true when the projectile has used up its pierce.
    private bool HitCell()
    {
        // First check enemies using their logical grid positions.
        // This works even when their hop animation moves their colliders.
        EnemyMovement[] enemies = FindObjectsByType<EnemyMovement>();

        foreach (EnemyMovement enemy in enemies)
        {
            if (!enemy || enemy.Cell != cell)
                continue;

            // Respect the projectile's enemy layer mask.
            if ((mask.value & (1 << enemy.gameObject.layer)) == 0)
                continue;

            IDamageable target = enemy.GetComponent<IDamageable>();

            if (target == null || !hitTargets.Add(target))
                continue;

            target.Hit(transform.position, damage);

            if (pierceLeft-- <= 0)
                return true;
        }

        // Keep the original physics detection for damageable objects
        // that don't use EnemyMovement.
        var cols = Physics2D.OverlapBoxAll(
            board.CellToWorld(cell),
            Vector2.one * board.cellSize * 0.8f,
            0f,
            mask
        );

        foreach (var c in cols)
        {
            if (!c)
                continue;

            // Enemies are already checked by their logical grid cell.
            if (c.GetComponentInParent<EnemyMovement>() != null)
                continue;

            if (!c.TryGetComponent<IDamageable>(out var target))
                continue;

            if (!hitTargets.Add(target))
                continue;

            target.Hit(transform.position, damage);

            if (pierceLeft-- <= 0)
                return true;
        }

        return false;
    }
}
