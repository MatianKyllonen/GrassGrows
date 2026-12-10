
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKnockbackable
{
    void Knockback(Vector2Int direction, int distance);
}

public abstract class EnemyMovement : MonoBehaviour, IKnockbackable
{
    public BoardGrid board;
    public PlayerController player;
    public LayerMask enemyMask;
    public Animator root;

    [Header("Audio")]
    public AudioClip moveSFX;
    public AudioClip chargeSFX;
    public AudioClip knockbackSFX;

    private bool movementInProgress;
    private Vector2Int movementFromCell;
    private Vector2Int movementTargetCell;

    protected SpriteRenderer sprite;

    [HideInInspector]
    public Vector2Int forward = Vector2Int.left;

    private static readonly List<EnemyMovement> all =
        new List<EnemyMovement>();

    public Vector2Int Cell => cell;
    public static IReadOnlyList<EnemyMovement> All => all;

    // Slides this piece to a square, claiming it immediately
    public void SlideTo(Vector2Int target, float duration)
    {
        StartCoroutine(Slide(target, duration));
    }

    protected IEnumerator Slide(Vector2Int target, float duration)
    {
        Vector3 start = transform.position;
        Vector3 end = board.CellToWorld(target, start.z);

        BeginCellMovement(target);

        duration = Mathf.Max(0.01f, duration);

        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float e = t * t * (3f - 2f * t);
            transform.position = Vector3.Lerp(start, end, e);
            yield return null;
        }

        transform.position = end;
        FinishCellMovement();
    }

    protected virtual void OnEnable()
    {
        all.Add(this);
    }

    protected virtual void OnDisable()
    {
        all.Remove(this);
    }

    [Header("Charge")]
    [Tooltip("On: always travels the full range. Off: stops early if the next square would not bring it closer to the player.")]
    public bool forceFullRange = false;

    [Header("Knockback")]
    public float knockbackTime = 0.12f;
    [Tooltip("Brief freeze after being pushed. The enemy then carries on with whatever it was doing.")]
    public float knockbackPause = 0.10f;
    [Tooltip("Subtracted from incoming knockback distance. Use for heavy pieces.")]
    public int knockbackResistance = 0;

    private bool knockbackActive;
    private float knockbackPauseUntil;
    private int knockbackVersion;
    private Coroutine knockbackCo;
    private Vector2Int totalShift;                // all knockback displacement so far
    protected Vector2Int waitShift;               // displacement that happened during the last Wait()

    protected bool IsKnockedBack =>
        knockbackActive || Time.time < knockbackPauseUntil;

    // Override to refuse pushes (e.g. while the knight is vanished)
    protected virtual bool CanBeKnockedBack => true;

    private bool hasEnteredBoard;

    private Enemy enemy;
    private Color baseColor = Color.white;

    // ---------- Slow ----------

    private float slowUntil;
    private float slowStrength;

    // ---------- Stun ----------

    private float stunUntil;
    private bool isStunned;
    private Coroutine stunCoroutine;

    protected Vector2Int cell;

    // Perpendicular to forward.
    protected Vector2Int Side =>
        new Vector2Int(
            forward.y != 0 ? 1 : 0,
            forward.x != 0 ? 1 : 0
        );

    protected virtual void Start()
    {
        board = GameManager.instance.board;
        player = GameManager.instance.player;

        sprite = GetComponentInChildren<SpriteRenderer>();
        enemy = GetComponent<Enemy>();

        cell = board.WorldToCell(transform.position);
        hasEnteredBoard = IsInsideBoard(cell);

        transform.position =
            board.CellToWorld(cell, transform.position.z);

        StartCoroutine(Brain());
    }

    private void BeginCellMovement(Vector2Int target)
    {
        movementFromCell = cell;
        movementTargetCell = target;
        movementInProgress = true;

        cell = target;

        if (IsInsideBoard(cell))
            hasEnteredBoard = true;
    }

    private void FinishCellMovement()
    {
        movementInProgress = false;
    }

    private void SnapToBestCellOnStun()
    {
        if (board == null)
            return;

        if (movementInProgress)
        {
            Vector3 previousPosition =
                board.CellToWorld(movementFromCell, transform.position.z);

            Vector3 targetPosition =
                board.CellToWorld(movementTargetCell, transform.position.z);

            float previousDistance =
                Vector2.Distance(transform.position, previousPosition);

            float targetDistance =
                Vector2.Distance(transform.position, targetPosition);

            // Only complete the move if the enemy is at least
            // 0.2 units closer to the destination.
            if (previousDistance - targetDistance >= 0.2f)
                cell = movementTargetCell;
            else
                cell = movementFromCell;
        }

        transform.position =
            board.CellToWorld(cell, transform.position.z);

        movementInProgress = false;
    }

    // ---------- Status Effects ----------

    public void ApplySlow(float amount, float duration)
    {
        if (duration <= 0f || amount <= 0f)
            return;

        amount = Mathf.Clamp(amount, 0f, 0.9f);

        // Keep the strongest slow and the longest expiry.
        slowStrength = Mathf.Max(slowStrength, amount);
        slowUntil = Mathf.Max(slowUntil, Time.time + duration);
    }

    public void ApplyStun(float duration)
    {
        if (duration <= 0f || !isActiveAndEnabled)
            return;

        stunUntil = Mathf.Max(stunUntil, Time.time + duration);

        // An existing stun is extended by the new deadline.
        if (isStunned)
            return;

        isStunned = true;

        // Interrupt current movement or attack behaviour.
        StopAllCoroutines();
        knockbackActive = false;
        knockbackPauseUntil = 0f;
        knockbackCo = null;

        SnapToBestCellOnStun();

        ResetAnimation();

        stunCoroutine = StartCoroutine(StunRoutine());
    }

    private IEnumerator StunRoutine()
    {
        while (Time.time < stunUntil)
            yield return null;

        isStunned = false;
        stunCoroutine = null;

        if (enemy == null || !enemy.IsDead)
            StartCoroutine(Brain());
    }

    private float GetMovementDuration(float duration)
    {
        if (Time.time < slowUntil)
        {
            float speedMultiplier = 1f - slowStrength;
            duration /= Mathf.Max(0.1f, speedMultiplier);
        }
        else
        {
            slowStrength = 0f;
        }

        return Mathf.Max(0.01f, duration);
    }

    private void ResetAnimation()
    {
        if (root == null) return;

        // Rebind() resets every parameter to its default, so remember the floats
        // (HopSpeed, WindUpSpeed, ChargeSpeed...) and put them back afterwards.
        var parameters = root.parameters;
        var floats = new float[parameters.Length];
        sprite.color = Color.white;

        for (int i = 0; i < parameters.Length; i++)
            if (parameters[i].type == AnimatorControllerParameterType.Float)
                floats[i] = root.GetFloat(parameters[i].nameHash);

        root.Rebind();
        root.Update(0f);

        for (int i = 0; i < parameters.Length; i++)
            if (parameters[i].type == AnimatorControllerParameterType.Float)
                root.SetFloat(parameters[i].nameHash, floats[i]);
    }

    // ---------- Planning ----------

    protected int PlanSteps(Vector2Int direction, int range)
    {
        if (forceFullRange)
            return range;

        Vector2Int aim = player.Cell;

        int best = 0;
        int bestDist = (aim - cell).sqrMagnitude;

        Vector2Int c = cell;

        for (int i = 1; i <= range; i++)
        {
            c += direction;

            if (!CanEnter(c))
                break;

            int d = (aim - c).sqrMagnitude;

            if (d < bestDist)
            {
                bestDist = d;
                best = i;
            }
        }

        return best;
    }

    // ---------- Charge ----------

    // singleHop: the hop animation plays once at normal speed for the whole charge,
    // instead of restarting on every square.
    protected IEnumerator Charge(Vector2Int direction, int steps, float cellTime, bool singleHop = false)
    {
        if (chargeSFX && AudioManager.Instance) AudioManager.Instance.PlaySound(chargeSFX, 0.45f, 0.1f);
        bool hopping = false;

        for (int i = 0; i < steps; i++)
        {
            Vector2Int next = cell + direction;

            if (!CanEnter(next))
            {
                if (i == 0 && waitShift != Vector2Int.zero)
                    yield return HopInPlace(cellTime);
                break;
            }

            if (singleHop && !hopping)
            {
                hopping = true;
                if (root)
                {
                    root.ResetTrigger("HopEnd");
                    root.SetTrigger("Hop");
                }
            }

            yield return Move(next, cellTime, !singleHop);

            if (player.Cell == cell)
            {
                player.TakeHit();
                break;
            }

            if (player.IsDead)
            {
                if (hopping && root) root.SetTrigger("HopEnd");
                yield break;
            }
        }

        if (hopping && root) root.SetTrigger("HopEnd");
    }

    // ---------- Direction ----------

    protected Vector2Int DirToPlayer()
    {
        Vector2Int d = player.Cell - cell;

        if (d == Vector2Int.zero)
            return forward;

        if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
        {
            return new Vector2Int(
                (int)Mathf.Sign(d.x), 0
            );
        }

        return new Vector2Int(
            0, (int)Mathf.Sign(d.y)
        );
    }

    // ---------- Board ----------

    protected bool IsInsideBoard(Vector2Int c)
    {
        return c.x >= 0 &&
               c.x < board.size.x &&
               c.y >= 0 &&
               c.y < board.size.y;
    }

    protected abstract IEnumerator Brain();

    protected bool CanEnter(Vector2Int c)
    {
        bool insideBoard = IsInsideBoard(c);

        // Enemies that entered the board cannot leave it.
        if (hasEnteredBoard && !insideBoard)
            return false;

        if (insideBoard && board.IsBlocked(c))
            return false;

        // Check squares claimed by other enemies.
        foreach (var e in all)
        {
            if (e != this && e.cell == c)
                return false;
        }

        // Check physical enemy colliders.
        foreach (var h in Physics2D.OverlapPointAll(
            board.CellToWorld(c), enemyMask))
        {
            if (h.gameObject != gameObject)
                return false;
        }

        return true;
    }

    protected void FacePlayer()
    {
        if (!sprite) return;

        Vector2Int direction = player.Cell - cell;

        if (direction.x != 0)
            sprite.flipX = direction.x < 0;
    }

    // ---------- Knockback ----------

    public void Knockback(Vector2Int direction, int distance)
    {
        if (enemy != null && enemy.IsDead) return;
        if (direction == Vector2Int.zero) return;
        if (!CanBeKnockedBack) return;

        distance -= knockbackResistance;
        if (distance <= 0) return;

        Vector2Int target = cell;
        for (int i = 0; i < distance; i++)
        {
            Vector2Int next = target + direction;
            if (next == player.Cell || !CanEnter(next)) break;
            target = next;
        }

        // Blocked: no movement, but still a brief pause
        if (target == cell)
        {
            knockbackPauseUntil = Mathf.Max(knockbackPauseUntil, Time.time + knockbackPause);
            return;
        }

        // Only the previous knockback is replaced. The brain keeps running.

        totalShift += target - cell;
        knockbackVersion++;
        if (knockbackCo != null) StopCoroutine(knockbackCo);
        knockbackCo = StartCoroutine(KnockbackRoutine(target));
    }

    private IEnumerator KnockbackRoutine(Vector2Int target)
    {
        if (knockbackSFX && AudioManager.Instance) AudioManager.Instance.PlaySound(knockbackSFX, 0.4f, 0.08f);
        knockbackActive = true;

        Vector3 start = transform.position;
        Vector3 end = board.CellToWorld(target, start.z);

        cell = target;
        if (IsInsideBoard(cell)) hasEnteredBoard = true;

        float duration = Mathf.Max(0.01f, knockbackTime);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float e = 1f - (1f - t) * (1f - t);
            transform.position = Vector3.Lerp(start, end, e);
            yield return null;
        }

        transform.position = end;

        knockbackActive = false;
        knockbackPauseUntil = Time.time + knockbackPause;
        knockbackCo = null;
    }

    // Like WaitForSeconds, but the clock doesn't run while the enemy is being knocked back
    protected IEnumerator Wait(float seconds)
    {
        Vector2Int startShift = totalShift;

        float t = 0f;
        while (t < seconds)
        {
            if (!IsKnockedBack) t += Time.deltaTime;
            yield return null;
        }

        // How far knockback moved us while we were committed to a plan
        waitShift = totalShift - startShift;
    }

    // Plays the hop without moving. Used when a displaced step is no longer possible.
    protected IEnumerator HopInPlace(float duration)
    {
        while (IsKnockedBack) yield return null;

        FacePlayer();
        duration = GetMovementDuration(duration);

        if (root) root.SetTrigger("Hop");
        yield return new WaitForSeconds(duration);
        if (root) root.SetTrigger("HopEnd");
    }

    // ---------- Normal Movement ----------

    protected IEnumerator Move(Vector2Int target, float duration, bool playHop = true)
    {
        if (moveSFX && AudioManager.Instance) AudioManager.Instance.PlaySound(moveSFX, 0.2f, 0.12f);
        Vector2Int step = target - cell;
        bool waited = false;

        while (IsKnockedBack)
        {
            waited = true;
            yield return null;
        }

        if (waited)
        {
            target = cell + step;

            if (!CanEnter(target))
            {
                yield return HopInPlace(duration);
                yield break;
            }
        }

        FacePlayer();
        duration = GetMovementDuration(duration);

        int version = knockbackVersion;

        Vector3 start = transform.position;
        Vector3 end = board.CellToWorld(target, start.z);

        BeginCellMovement(target);

        if (root && playHop)
            root.SetTrigger("Hop");

        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            if (version != knockbackVersion)
            {
                movementInProgress = false;

                if (root && playHop)
                    root.SetTrigger("HopEnd");

                yield break;
            }

            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        if (version != knockbackVersion)
        {
            movementInProgress = false;

            if (root && playHop)
                root.SetTrigger("HopEnd");

            yield break;
        }

        if (root)
            root.SetTrigger("HopEnd");

        transform.position = end;
        FinishCellMovement();
    }
}
