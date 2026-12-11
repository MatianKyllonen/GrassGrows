using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public interface IDamageable
{
    void Hit(Vector2 from, int damage);
}

public class PlayerController : MonoBehaviour
{
    public BoardGrid board;
    public LayerMask enemyMask;

    [Header("Step")]
    public float stepTime = 0.10f;
    public float stepCooldown = 0.03f;
    public float hopClipLength = 0.3f;
    [Tooltip("Fastest a step can ever be, no matter how many speed bonuses stack")]
    public float minStepTime = 0.05f;

    [Header("Speed Debug (read only, updates live)")]
    [SerializeField] private float effectiveStepTimeDebug;
    [SerializeField] private float speedMultiplierDebug = 1f;

    [Header("Dash")]
    public float dashChargeTime = 1.5f;
    public bool canMoveWhileCharging = false;
    public int dashDistance = 2;
    public float dashTime = 0.12f;
    public float dashCooldown = 0.5f;
    public int dashDamage = 1;

    [Header("Dash Afterimage")]
    [Range(0f, 1f)]
    public float dashAfterimageOpacity = 0.25f;

    public float dashAfterimageLifetime = 0.15f;
    public float dashAfterimageInterval = 0.025f;

    public event System.Action<Vector2Int, Vector2Int> onDashed;
    public event System.Action<Vector2Int> onDashCellPassed;   // fires as each square is reached
    private int lastChargeTick;

    public float ChargeProgress =>
        Mathf.Clamp01(chargeHeld / dashChargeTime);

    private bool isCharging;
    private float chargeHeld;

    [Header("Dash Flash")]
    public float readyPulseSpeed = 5f;

    [Header("Dash Cooldown UI")]
    public Image dashCooldownImage;

    [Range(0f, 1f)]
    public float minFlashOpacity = 0.2f;

    [Range(0f, 1f)]
    public float maxFlashOpacity = 0.65f;

    private MaterialPropertyBlock flashProperties;

    public float attackBuffer = 0.2f;
    private float attackBufferLeft;

    public float dashBuffer = 0.2f;
    private float dashBufferLeft;

    private bool dashQueued;

    [Header("Attack")]
    public int attackDamage = 1;
    public float attackStartup = 0.12f;
    public float attackActive = 0.06f;
    public float attackRecovery = 0.25f;
    public GameObject attackEffectPrefab;
    public event System.Action<Vector2Int> onAttackCellHit;
    public event System.Action<Enemy> onAttackEnemyHit;
    public event System.Action onAttackLanded;
    public event System.Action<Vector2Int> onDashEnded;
    public event System.Func<bool> onBeforeFatalHit;

    [Header("Health")]
    public int maxHealth = 3;
    public float invincibilityTime = 1.2f;
    public float blinkInterval = 0.08f;

    [Header("Heal")]
    public float healHoldTime = 1f;
    public int healAmount = 1;
    public GameObject healEffectPrefab;

    [Header("Knockback")]
    public int attackKnockback = 0;         // squares an attack pushes enemies. 0 = off
    public int healKnockbackDistance = 0;   // squares the heal shockwave pushes. 0 = off
    public int healKnockbackRadius = 0;     // shockwave reach in squares around the player

    [Tooltip("Cooldown after each completed heal")]
    public float healActionCooldown = 0.5f;

    private float healActionCooldownLeft;

    public bool IsHealing => isHealing;

    [Range(0f, 1f)]
    public float healXpCostFraction = 0.25f;

    public UnityEvent onHealed;

    public float HealProgress =>
        Mathf.Clamp01(healHeld / healHoldTime);

    private InputAction healAction;
    private bool isHealing;
    private float healHeld;

    [Tooltip("Contact radius as a fraction of cell size")]
    public float contactRadius = 0.35f;

    public UnityEvent<int, int> onHealthChanged;
    public UnityEvent onHit;
    public UnityEvent onDeath;

    [Header("Visuals")]
    public SpriteRenderer sprite;
    public Animator root;
    public Animator playerAnimator;

    [Header("Audio")]
    public AudioClip dashTickSFX;
    public AudioClip dashSlashSFX;
    public AudioClip slashSFX;
    public AudioClip healSFX;
    public AudioClip hurtSFX;

    [Header("Status Effect Audio")]
    public AudioClip bleedTickSFX;
    public AudioClip poisonTickSFX;
    public AudioClip frostBuildSFX;
    public AudioClip freezeSFX;


    // ---------- Public state ----------

    public Vector2Int Cell { get; private set; }
    public bool IsDashing { get; private set; }
    public int Health { get; private set; }
    public bool IsDead => Health <= 0;
    public bool IsInvincible => invincibleLeft > 0f;

    // ---------- Private state ----------

    private InputAction moveAction;
    private InputAction dashAction;
    private InputAction attackAction;

    private Vector2Int inputDir;
    private Vector2Int lastDir = Vector2Int.down;
    private int facingX = 1;

    private float dashCooldownLeft;
    private float stepCooldownLeft;
    private float invincibleLeft;

    private bool isMoving;
    private bool isAttacking;
    private Coroutine attackRoutine;
    private bool attackHitThisSwing;

    // ---------- Upgrade hooks ----------

    public event System.Action<Vector2Int, Vector2Int> onStepFinished;   // normal steps only
    public event System.Action<int> onHealOverflow;                      // healing that didn't fit (Overheal)

    // Set by the Overheal upgrade: lets you heal at full health, the extra becomes temporary health
    public bool allowOverheal;

    // After a heal completes, J must be released before the next heal can start
    private bool mustReleaseHeal;

    public bool IsCharging => isCharging;
    public void RefreshDashCooldown() => dashCooldownLeft = 0f;

    // ---------- Speed modifiers (Momentum, Adrenaline) ----------
    // Each modifier multiplies on top of stepTime. 1.5 = 50% faster.

    private readonly Dictionary<object, float> speedMods = new Dictionary<object, float>();

    public float SpeedMultiplier
    {
        get
        {
            float m = 1f;

            foreach (float mod in speedMods.Values)
                m *= mod;

            return Mathf.Max(0.1f, m);
        }
    }

    public float EffectiveStepTime =>
        Mathf.Max(stepTime / SpeedMultiplier, Mathf.Min(minStepTime, stepTime));

    public void SetSpeedModifier(object key, float multiplier)
    {
        if (Mathf.Approximately(multiplier, 1f))
            speedMods.Remove(key);
        else
            speedMods[key] = multiplier;

        RefreshHopSpeed();
        UpdateSpeedDebug();
    }

    private void UpdateSpeedDebug()
    {
        effectiveStepTimeDebug = EffectiveStepTime;
        speedMultiplierDebug = SpeedMultiplier;
    }

    // ---------- Healing helpers ----------

    // Shared by CompleteHeal and RestoreHealth. Healing that doesn't fit goes to onHealOverflow.
    private void ApplyHeal(int amount)
    {
        int before = Health;
        Health = Mathf.Min(maxHealth, Health + amount);

        int overflow = before + amount - Health;
        if (overflow > 0) onHealOverflow?.Invoke(overflow);
    }

    // A hit is soaked by temporary health first. Returns true if it was absorbed.
    private bool TryAbsorbWithTempHealth()
    {
        if (!TryGetComponent<TemporaryHealth>(out var temp) || !temp.Absorb())
            return false;

        CancelCharge();
        CancelAttack();
        CancelHeal();

        attackBufferLeft = 0f;
        dashBufferLeft = 0f;
        dashQueued = false;

        onHit?.Invoke();
        StartCoroutine(Invincibility());
        return true;
    }

    // ---------- Initialization ----------

    private void Awake()
    {
        Health = maxHealth;

        moveAction = new InputAction(
            "Move",
            InputActionType.Value
        );

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        moveAction.AddBinding("<Gamepad>/leftStick");

        healAction = new InputAction(
            "Heal",
            InputActionType.Button
        );

        healAction.AddBinding("<Keyboard>/j");
        healAction.AddBinding("<Gamepad>/buttonNorth");

        dashAction = new InputAction(
            "Dash",
            InputActionType.Button
        );

        dashAction.AddBinding("<Keyboard>/space");
        dashAction.AddBinding("<Gamepad>/buttonSouth");

        attackAction = new InputAction(
            "Attack",
            InputActionType.Button
        );

        attackAction.AddBinding("<Keyboard>/k");
        attackAction.AddBinding("<Gamepad>/buttonWest");

        if (!sprite)
            sprite = GetComponentInChildren<SpriteRenderer>();

        flashProperties = new MaterialPropertyBlock();

        ResetFlash();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        dashAction.Enable();
        attackAction.Enable();
        healAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        dashAction.Disable();
        attackAction.Disable();
        healAction.Disable();
    }

    private void Start()
    {
        Cell = board.WorldToCell(transform.position);

        transform.position = board.CellToWorld(
            Cell,
            transform.position.z
        );

        onHealthChanged?.Invoke(Health, maxHealth);

        RefreshHopSpeed();
        RefreshChargeSpeed();
        UpdateSpeedDebug();
    }

    public void RefreshHopSpeed()
    {
        if (root)
            root.SetFloat("HopSpeed", hopClipLength / EffectiveStepTime);
    }

    public void RefreshHealSpeed()
    {
        if (playerAnimator)
            playerAnimator.SetFloat("HealSpeed", 0.99f / healHoldTime);
    }

    public void RefreshAttackSpeed()
    {
        if (playerAnimator)
        {
            playerAnimator.SetFloat("AttackSpeed", 0.43f / attackRecovery);

        }
    }


    public void RefreshChargeSpeed()
    {
        if (playerAnimator)
            playerAnimator.SetFloat(
                "ChargeSpeed",
                0.75f / dashChargeTime
            );
    }

    // ---------- Update ----------

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );


        if (Input.GetKeyDown(KeyCode.G))
            Die();

        // Keeps the Inspector values honest even when stepTime changes from a stat card
        UpdateSpeedDebug();

        if (Time.timeScale == 0f) return;
        if (IsDead) return;

        invincibleLeft -= Time.deltaTime;
        healActionCooldownLeft -= Time.deltaTime;

        CheckContact();

        dashCooldownLeft -= Time.deltaTime;
        stepCooldownLeft -= Time.deltaTime;
        attackBufferLeft -= Time.deltaTime;

        UpdateDashCooldownUI();

        // Read movement input
        Vector2 raw = moveAction.ReadValue<Vector2>();

        if (Mathf.Abs(raw.x) > Mathf.Abs(raw.y))
        {
            inputDir = Mathf.Abs(raw.x) > 0.5f
                ? new Vector2Int((int)Mathf.Sign(raw.x), 0)
                : Vector2Int.zero;
        }
        else
        {
            inputDir = Mathf.Abs(raw.y) > 0.5f
                ? new Vector2Int(0, (int)Mathf.Sign(raw.y))
                : Vector2Int.zero;
        }

        if (!isAttacking)
        {
            if (inputDir != Vector2Int.zero)
                lastDir = inputDir;

            if (inputDir.x != 0)
            {
                facingX = inputDir.x;

                if (sprite)
                    sprite.flipX = facingX < 0;
            }
        }

        bool attackPressed = attackAction.WasPressedThisFrame();
        bool inHop = isMoving && !IsDashing;

        // Attack buffering
        if (inHop && !isCharging &&
            (attackPressed || attackAction.IsPressed()))
        {
            attackBufferLeft = attackBuffer;
        }

        // Dash buffering
        if (dashAction.WasPressedThisFrame())
        {
            dashBufferLeft = dashBuffer;
            dashQueued = true;
        }

        if (dashAction.IsPressed() && dashQueued)
        {
            dashBufferLeft = dashBuffer;
        }

        if (dashBufferLeft > 0f)
        {
            dashBufferLeft -= Time.deltaTime;
        }
        else if (!dashAction.IsPressed())
        {
            dashQueued = false;
        }

        if (isMoving) return;
        if (isAttacking) return;

        // ---- Heal ----

        if (mustReleaseHeal)
        {
            if (!healAction.IsPressed())
                mustReleaseHeal = false;
        }

        if (isHealing)
        {
            if (playerAnimator)
                playerAnimator.SetBool("isHealing", true);

            // Clear buffered actions while healing.
            attackBufferLeft = 0f;
            dashBufferLeft = 0f;
            dashQueued = false;

            if (!healAction.IsPressed() || !CanHeal())
            {
                CancelHeal();
            }
            else
            {
                healHeld += Time.deltaTime;

                if (healHeld >= healHoldTime)
                {
                    CompleteHeal();

                    // Require a fresh button press for the next heal.
                    mustReleaseHeal = true;
                }

                return;
            }
        }
        else if (!mustReleaseHeal &&
                 !isCharging &&
                 healAction.IsPressed() &&
                 CanHeal())
        {
            if (healActionCooldownLeft > 0f)
                return;

            isHealing = true;
            healHeld = 0f;

            attackBufferLeft = 0f;
            dashBufferLeft = 0f;
            dashQueued = false;

            return;
        }
        // ---- Post-heal action cooldown ----

        // Prevent movement, attacking and dashing
        // until the cooldown has completely finished.
        if (healActionCooldownLeft > 0f)
        {
            attackBufferLeft = 0f;
            dashBufferLeft = 0f;
            dashQueued = false;

            return;
        }

        // ---- Attack ----

        if (!isCharging &&
            (attackPressed || attackBufferLeft > 0f))
        {
            attackBufferLeft = 0f;
            attackRoutine = StartCoroutine(Attack());
            return;
        }

        // ---- Dash charge ----

        if (!isCharging &&
            dashQueued &&
            dashCooldownLeft <= 0f)
        {
            dashQueued = false;
            dashBufferLeft = 0f;

            isCharging = true;
            chargeHeld = 0f;
            lastChargeTick = 0;

            playerAnimator.SetBool("Charging", true);
        }

        if (isCharging)
        {
            if (dashAction.IsPressed())
            {
                chargeHeld += Time.deltaTime;

                UpdateChargeVisual();
                UpdateChargeTicks();
            }
            else
            {
                bool ready = chargeHeld >= dashChargeTime;

                CancelCharge();

                if (ready)
                    TryDash();

                return;
            }

            if (!canMoveWhileCharging)
                return;
        }

        // ---- Normal movement ----

        if (inputDir != Vector2Int.zero &&
            stepCooldownLeft <= 0f)
        {
            TryStep(inputDir);
        }
    }

    // ---------- Healing ----------

    private int HealCost =>
        PlayerProgression.Instance
            ? PlayerProgression.Instance.CostFromFraction(
                healXpCostFraction
            )
            : int.MaxValue;

    // With Overheal you may heal at full health (the extra becomes temporary health)
    private bool CanHeal() =>
        !IsDead &&
        (Health < maxHealth || allowOverheal) &&
        PlayerProgression.Instance != null &&
        PlayerProgression.Instance.XP >= HealCost;

    private void CompleteHeal()
    {
        if (!PlayerProgression.Instance ||
            !PlayerProgression.Instance.TrySpendXP(HealCost))
        {
            CancelHeal();
            return;
        }

        AudioManager.Instance.PlaySound(healSFX, 1f);

        if (healEffectPrefab)
        {
            GameObject effect = Instantiate(
                healEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 1.5f);
        }

        // Anything that doesn't fit is reported through onHealOverflow (Overheal)
        ApplyHeal(healAmount);

        onHealthChanged?.Invoke(Health, maxHealth);
        onHealed?.Invoke();
        HealShockwave();

        // End this heal successfully. Do not call CancelHeal.
        isHealing = false;
        healHeld = 0f;

        // Prevent other actions briefly after healing.
        healActionCooldownLeft = healActionCooldown;

        if (playerAnimator)
        {
            playerAnimator.ResetTrigger("CancelHeal");
            playerAnimator.SetBool("isHealing", false);
        }
    }

    private void CancelHeal(bool animatorCancel = true)
    {
        if (playerAnimator)
        {
            playerAnimator.SetBool("isHealing", false);

            if (animatorCancel)
                playerAnimator.SetTrigger("CancelHeal");
        }

        isHealing = false;
        healHeld = 0f;
    }

    private void HealShockwave()
    {
        if (healKnockbackDistance <= 0 || healKnockbackRadius <= 0) return;

        // Square area around the player, so diagonals are covered too
        Vector2 size = Vector2.one * (healKnockbackRadius * 2 + 1) * board.cellSize;
        var hits = Physics2D.OverlapBoxAll(transform.position, size, 0f, enemyMask);

        var pushed = new HashSet<GameObject>();
        foreach (var h in hits)
        {
            if (!pushed.Add(h.gameObject)) continue;
            if (!h.TryGetComponent<IKnockbackable>(out var k)) continue;

            // Push straight away from the player along the longer axis
            Vector2Int delta = board.WorldToCell(h.transform.position) - Cell;
            if (delta == Vector2Int.zero) delta = new Vector2Int(facingX, 0);

            Vector2Int dir = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y)
                ? new Vector2Int((int)Mathf.Sign(delta.x), 0)
                : new Vector2Int(0, (int)Mathf.Sign(delta.y));

            k.Knockback(dir, healKnockbackDistance);
        }
    }

    // ---------- Attack ----------

    private IEnumerator Attack()
    {
        isAttacking = true;
        attackBufferLeft = 0f;

        AudioManager.Instance.PlaySound(slashSFX, 0.5f);

        Vector2Int dir = new Vector2Int(facingX, 0);
        Vector2Int target = Cell + dir;

        if (sprite)
            sprite.flipX = facingX < 0;

        playerAnimator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackStartup);

        onAttackCellHit?.Invoke(target);


        var alreadyHit = new HashSet<Collider2D>();
        attackHitThisSwing = false;

        float t = 0f;

        do
        {
            HitCell(target, alreadyHit);

            t += Time.deltaTime;

            yield return null;

        } while (t < attackActive);

        if (attackHitThisSwing) onAttackLanded?.Invoke();

        yield return new WaitForSeconds(attackRecovery);

        isAttacking = false;
        attackRoutine = null;

        // Holding the attack button automatically starts another swing
        // as soon as the current swing's recovery has finished.
        if (attackAction.IsPressed() &&
            !IsDead &&
            !isMoving &&
            !isHealing &&
            !isCharging &&
            healActionCooldownLeft <= 0f)
        {
            attackRoutine = StartCoroutine(Attack());
        }
    }

    private void HitCell(
        Vector2Int c,
        HashSet<Collider2D> alreadyHit)
    {
        Vector2 size = Vector2.one * board.cellSize * 0.8f;

        var hits = Physics2D.OverlapBoxAll(
            board.CellToWorld(c),
            size,
            0f,
            enemyMask
        );

        foreach (var h in hits)
        {
            if (alreadyHit.Add(h) && h.TryGetComponent<IDamageable>(out var d))
            {
                // Damage modifiers (Last Stand, Fork) are applied inside Enemy.Hit
                d.Hit(transform.position, attackDamage);
                attackHitThisSwing = true;
                if (h.TryGetComponent<Enemy>(out var enemy))
                    onAttackEnemyHit?.Invoke(enemy);

                if (attackEffectPrefab)
                {
                    GameObject effect = Instantiate(attackEffectPrefab, h.gameObject.transform.position, Quaternion.identity);
                    Destroy(effect, 1f);
                }

                // Push along the swing direction (facing is locked during an attack)
                if (attackKnockback > 0 &&
                    h.TryGetComponent<IKnockbackable>(out var k))
                {
                    k.Knockback(new Vector2Int(facingX, 0), attackKnockback);
                }
            }
        }
    }

    private void CancelAttack()
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);

        attackRoutine = null;
        isAttacking = false;
    }

    // ---------- Dash charge visuals ----------

    private void CreateDashAfterimage()
    {
        if (!sprite || !sprite.sprite)
            return;

        // Create a snapshot of the player's current sprite.
        GameObject afterimage = new GameObject("Dash Afterimage");

        afterimage.transform.position = sprite.transform.position;
        afterimage.transform.rotation = sprite.transform.rotation;
        afterimage.transform.localScale = sprite.transform.lossyScale;

        SpriteRenderer afterimageRenderer =
            afterimage.AddComponent<SpriteRenderer>();

        // Copy the current sprite and its visual settings.
        afterimageRenderer.sprite = sprite.sprite;
        afterimageRenderer.flipX = sprite.flipX;
        afterimageRenderer.flipY = sprite.flipY;

        afterimageRenderer.sortingLayerID = sprite.sortingLayerID;
        afterimageRenderer.sortingOrder = sprite.sortingOrder - 1;

        afterimageRenderer.sharedMaterial = sprite.sharedMaterial;
        afterimageRenderer.maskInteraction = sprite.maskInteraction;

        afterimageRenderer.drawMode = sprite.drawMode;
        afterimageRenderer.size = sprite.size;

        Color color = sprite.color;
        color.a *= dashAfterimageOpacity;
        afterimageRenderer.color = color;

        StartCoroutine(FadeAfterimage(
            afterimageRenderer,
            dashAfterimageLifetime
        ));
    }

    private IEnumerator FadeAfterimage(
    SpriteRenderer afterimage,
    float duration)
    {
        if (duration <= 0f)
        {
            Destroy(afterimage.gameObject);
            yield break;
        }

        Color startColor = afterimage.color;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / duration);

            Color color = startColor;
            color.a = Mathf.Lerp(startColor.a, 0f, progress);

            afterimage.color = color;

            yield return null;
        }

        Destroy(afterimage.gameObject);
    }

    private void UpdateChargeVisual()
    {
        if (!sprite) return;

        if (chargeHeld < dashChargeTime)
        {
            ResetFlash();
            return;
        }

        float flashAmount = Mathf.Lerp(
            minFlashOpacity,
            maxFlashOpacity,
            Mathf.PingPong(
                Time.time * readyPulseSpeed,
                1f
            )
        );

        sprite.GetPropertyBlock(flashProperties);

        flashProperties.SetFloat(
            "_FlashAmount",
            flashAmount
        );

        sprite.SetPropertyBlock(flashProperties);
    }

    private void ResetFlash()
    {
        if (!sprite || flashProperties == null)
            return;

        sprite.GetPropertyBlock(flashProperties);

        flashProperties.SetFloat(
            "_FlashAmount",
            0f
        );

        sprite.SetPropertyBlock(flashProperties);
    }

    private void CancelCharge()
    {
        isCharging = false;
        chargeHeld = 0f;

        ResetFlash();

        if (playerAnimator)
            playerAnimator.SetBool("Charging", false);
    }

    private void UpdateChargeTicks()
    {
        int tick = Mathf.FloorToInt(ChargeProgress * 3f);

        tick = Mathf.Min(tick, 3);

        if (tick > lastChargeTick)
        {
            lastChargeTick = tick;

            if (dashTickSFX)
            {
                AudioManager.Instance.PlaySound(
                    dashTickSFX,
                    0.5f
                );
            }
        }
    }

    // ---------- Movement ----------

    private void TryStep(Vector2Int dir)
    {
        Vector2Int target = Cell + dir;

        if (board.IsBlocked(target))
            return;

        StartCoroutine(
            MoveTo(target, EffectiveStepTime, false)
        );
    }

    private bool TryDash()
    {
        Vector2Int dir =
            inputDir != Vector2Int.zero
                ? inputDir
                : lastDir;

        int n = 0;

        for (int i = 1; i <= dashDistance; i++)
        {
            if (board.IsBlocked(Cell + dir * i))
                break;

            n = i;
        }

        if (n == 0)
            return false;

        dashCooldownLeft = dashCooldown;

        StartCoroutine(
            MoveTo(Cell + dir * n, dashTime, true)
        );

        AudioManager.Instance.PlaySound(
            dashSlashSFX,
            0.5f
        );

        return true;
    }

    private IEnumerator MoveTo(
        Vector2Int target,
        float duration,
        bool dash)
    {
        CancelCharge();

        isMoving = true;
        IsDashing = dash;

        Vector3 start = transform.position;

        Vector3 end = board.CellToWorld(
            target,
            start.z
        );

        Vector2Int from = Cell;
        Cell = target;

        // Check whether an enemy arrow is travelling into this cell.
        EnemyArrow.CheckPlayerCell(Cell);

        if (!dash)
        {
            root.ResetTrigger("HopEnd");
            root.SetTrigger("Hop");
        }

        // Dash bookkeeping: squares are processed as the player reaches them
        Vector2Int dashStep = Vector2Int.zero;
        int dashCells = 0;
        int nextCell = 0;
        var dashHit = new HashSet<Collider2D>();

        if (dash)
        {
            Vector2Int delta = target - from;
            dashStep = new Vector2Int(System.Math.Sign(delta.x), System.Math.Sign(delta.y));
            dashCells = Mathf.Max(Mathf.Abs(delta.x), Mathf.Abs(delta.y));
            onDashed?.Invoke(from, target);
        }

        float afterimageTimer = dashAfterimageInterval;   // start full so the first frame leaves an image

        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            float e = dash
                ? 1f - (1f - t) * (1f - t)
                : t * t * (3f - 2f * t);

            transform.position = Vector3.Lerp(start, end, e);

            if (dash)
            {
                // Afterimages
                afterimageTimer += Time.deltaTime;
                if (afterimageTimer >= dashAfterimageInterval)
                {
                    CreateDashAfterimage();
                    afterimageTimer = 0f;
                }

                // Per-square hits and fire, as each square is reached
                float travelled = Vector3.Distance(start, transform.position) / board.cellSize;

                while (nextCell <= dashCells &&
                    travelled >= (nextCell == 0 ? 0.5f : nextCell))
                {
                    DashPassCell(from + dashStep * nextCell, dashHit);
                    nextCell++;
                }
            }

            yield return null;
        }

        transform.position = end;

        if (dash)
        {
            while (nextCell <= dashCells)
            {
                DashPassCell(from + dashStep * nextCell, dashHit);
                nextCell++;
            }
            onDashEnded?.Invoke(target);
        }

        if (!dash)
        {
            root.SetTrigger("HopEnd");
            onStepFinished?.Invoke(from, target);
        }

        IsDashing = false;
        isMoving = false;

        // The gap between steps speeds up with the bonus too, otherwise it eats the gain
        stepCooldownLeft = stepCooldown / SpeedMultiplier;
    }

    // ---------- Dash attack ----------

    // Called the moment the dash reaches a square: damages what is there and lets upgrades react
    private void DashPassCell(Vector2Int c, HashSet<Collider2D> alreadyHit)
    {
        var hits = Physics2D.OverlapBoxAll(
            board.CellToWorld(c),
            Vector2.one * board.cellSize * 0.8f,
            0f,
            enemyMask
        );

        foreach (var h in hits)
        {
            // Damage modifiers (Last Stand, Fork) are applied inside Enemy.Hit
            if (alreadyHit.Add(h) && h.TryGetComponent<IDamageable>(out var d))
                d.Hit(transform.position, dashDamage);
        }

        onDashCellPassed?.Invoke(c);
    }

    // ---------- Health ----------

    public void AddMaxHealth(int amount)
    {
        maxHealth = Mathf.Max(1, maxHealth + amount);
        Health = Mathf.Clamp(Health + amount, 1, maxHealth);   // a penalty never drops you below 1
        onHealthChanged?.Invoke(Health, maxHealth);
    }

    public void TakeHit()
    {
        if (IsDead || IsDashing || IsInvincible)
            return;


        AudioManager.Instance.PlaySound(hurtSFX, 1f);

        // Temporary health absorbs the hit before normal health is affected.
        if (TryAbsorbWithTempHealth())
            return;

        if (Health <= 1 && onBeforeFatalHit != null && onBeforeFatalHit.Invoke())
        {
            onHit?.Invoke();
            onHealthChanged?.Invoke(Health, maxHealth);
            StartCoroutine(Invincibility());
            return;
        }

        Health--;
        CancelCharge();
        CancelAttack();
        CancelHeal();

        attackBufferLeft = 0f;
        dashBufferLeft = 0f;
        dashQueued = false;

        onHit?.Invoke();

        onHealthChanged?.Invoke(Health, maxHealth);

        if (IsDead)
        {
            Die();
            return;
        }

        StartCoroutine(Invincibility());
    }

    public void RestoreHealth(int amount)
    {
        if (IsDead || amount <= 0) return;

        int before = Health;
        ApplyHeal(amount);

        if (Health != before)
            onHealthChanged?.Invoke(Health, maxHealth);
    }

    public void SetHealthAfterSecondChance(int value)
    {
        Health = Mathf.Clamp(value, 1, maxHealth);
    }

    private void CheckContact()
    {
        if (IsDashing || IsInvincible)
            return;

        if (Physics2D.OverlapCircle(
            transform.position,
            board.cellSize * contactRadius,
            enemyMask))
        {
            TakeHit();
        }
    }

    private IEnumerator Invincibility()
    {
        invincibleLeft = invincibilityTime;

        while (invincibleLeft > 0f)
        {
            if (sprite)
                sprite.enabled = !sprite.enabled;

            yield return new WaitForSeconds(blinkInterval);
        }

        if (sprite)
            sprite.enabled = true;
    }

    private void UpdateDashCooldownUI()
    {
        if (!dashCooldownImage) return;

        bool onCooldown = dashCooldownLeft > 0f;

        dashCooldownImage.transform.parent.gameObject.SetActive(onCooldown);

        if (!onCooldown) return;

        float progress = 1f - (dashCooldownLeft / dashCooldown);

        dashCooldownImage.fillAmount = Mathf.Clamp01(progress);
    }

    private void Die()
    {
        Health = 0;
        dashCooldownImage.transform.parent.gameObject.SetActive(false);

        if (sprite)
            sprite.enabled = true;

        playerAnimator.SetTrigger("Die");

        Debug.Log("Player died!");

        onDeath?.Invoke();
    }
}