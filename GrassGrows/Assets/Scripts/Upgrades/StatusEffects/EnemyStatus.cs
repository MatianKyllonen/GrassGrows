
using UnityEngine;

// Added to an enemy the first time a status is applied to it.
public class EnemyStatus : MonoBehaviour
{
    private Enemy enemy;
    private EnemyMovement movement;
    private StatusEffectDisplay display;

    private Vector2Int lastCell;

    // Bleed
    private int bleedStacks;

    public int BleedStacks => bleedStacks;

    // Poison
    private float poisonUntil;
    private float nextPoisonTick;
    private GameObject poisonVisual;

    // Audio clips retained for delayed status damage.
    private AudioClip bleedTickSFX;
    private AudioClip poisonTickSFX;
    private AudioClip frostBuildSFX;
    private AudioClip freezeSFX;

    // Frost
    private float frost;
    private float frostWindowUntil;
    private float frozenUntil;
    private float immuneUntil;

    public bool IsFrozen => Time.time < frozenUntil;
    public bool IsBleeding => bleedStacks > 0;
    public bool IsPoisoned => Time.time < poisonUntil;

    public static EnemyStatus Of(Enemy e)
    {
        if (!e.TryGetComponent(out EnemyStatus status))
            status = e.gameObject.AddComponent<EnemyStatus>();

        return status;
    }

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
        movement = GetComponent<EnemyMovement>();

        if (movement)
            lastCell = movement.Cell;
    }

    // ---------- Icons ----------

    private void Show(
        StatusIconType type,
        float fill = 1f,
        float remaining = -1f,
        int count = 0)
    {
        if (!display)
            display = StatusEffectDisplay.Of(enemy);

        display.SetIcon(type, fill, remaining, count);
    }

    private void Hide(StatusIconType type)
    {
        if (display)
            display.RemoveIcon(type);
    }

    private void Pulse(StatusIconType type)
    {
        if (display)
            display.Pulse(type);
    }

    private void UpdateIcons(StatusStats s, float now)
    {
        // Bleed has no duration. Its icon displays its current stack count.
        if (bleedStacks > 0)
            Show(StatusIconType.Bleed, 1f, -1f, bleedStacks);
        else
            Hide(StatusIconType.Bleed);

        if (now < poisonUntil)
            Show(StatusIconType.Poison, 1f, poisonUntil - now);
        else
            Hide(StatusIconType.Poison);

        if (IsFrozen)
        {
            Hide(StatusIconType.Frost);
            Show(StatusIconType.Frozen, 1f, frozenUntil - now);
        }
        else
        {
            Hide(StatusIconType.Frozen);

            if (frost > 0f)
                Show(StatusIconType.Frost, frost / s.frostThreshold);
            else
                Hide(StatusIconType.Frost);
        }
    }

    // ---------- Applying ----------

    public void ApplyBleed(AudioClip tickSFX = null, int stacksToApply = 1)
    {
        var s = StatusStats.Instance;

        if (!s || enemy.IsDead)
            return;

        if (tickSFX)
            bleedTickSFX = tickSFX;

        // Add the requested number of stacks without exceeding the cap.
        bleedStacks = Mathf.Min(
            bleedStacks + Mathf.Max(1, stacksToApply),
            s.BleedMaxStacks);

        Show(StatusIconType.Bleed, 1f, -1f, bleedStacks);
    }

    public void ApplyPoison(AudioClip tickSFX = null)
    {
        var s = StatusStats.Instance;

        if (!s || enemy.IsDead)
            return;

        if (tickSFX)
            poisonTickSFX = tickSFX;

        float now = Time.time;
        bool wasPoisoned = now < poisonUntil;

        poisonUntil = Mathf.Max(
            poisonUntil,
            now + s.PoisonDuration);

        if (!wasPoisoned)
            nextPoisonTick = now + s.poisonTickInterval;

        if (!poisonVisual && s.poisonEffect)
        {
            poisonVisual = Instantiate(
                s.poisonEffect,
                transform.position,
                Quaternion.identity,
                transform);
        }
    }

    public void AddFrost(
        float amount,
        AudioClip buildupSFX = null,
        AudioClip onFreezeSFX = null)
    {
        var s = StatusStats.Instance;

        if (!s || enemy.IsDead)
            return;

        if (buildupSFX)
            frostBuildSFX = buildupSFX;

        if (onFreezeSFX)
            freezeSFX = onFreezeSFX;

        float now = Time.time;

        if (IsFrozen || now < immuneUntil)
            return;

        float previousFrost = frost;

        frost = Mathf.Min(
            s.frostThreshold,
            frost + amount * s.FrostBuildupMultiplier);

        if (frost > previousFrost)
            PlayStatusSound(frostBuildSFX, 0.5f, 0.18f);

        frostWindowUntil = now + s.frostWindow;

        enemy.ApplySlow(
            Mathf.Lerp(
                0.05f,
                s.maxFrostSlow,
                frost / s.frostThreshold),
            s.frostWindow);

        if (frost >= s.frostThreshold)
        {
            if (enemy.immovable)
                frost = s.frostThreshold - 1f;
            else
                Freeze(s);
        }
    }

    private void Freeze(StatusStats s)
    {
        PlayStatusSound(freezeSFX, 0.55f, 0.05f);

        float duration = s.FreezeDuration;

        frozenUntil = Time.time + duration;
        immuneUntil = frozenUntil + s.refreezeCooldown;
        frost = 0f;

        if (movement)
            movement.ApplyStun(duration);

        if (s.frozenEffect)
        {
            var fx = Instantiate(
                s.frozenEffect,
                transform.position,
                Quaternion.identity,
                transform);

            Destroy(fx, duration);
        }
    }

    private static void PlayStatusSound(
        AudioClip clip,
        float volume,
        float minInterval)
    {
        if (!clip || !AudioManager.Instance)
            return;

        AudioManager.Instance.PlaySound(
            clip, volume, minInterval);
    }

    // ---------- Ticking ----------

    private void Update()
    {
        var s = StatusStats.Instance;

        if (!s || !enemy || enemy.IsDead)
            return;

        float now = Time.time;

        UpdateIcons(s, now);

        // Bleed: one damage burst and one stack removed per cell change.
        if (movement)
        {
            Vector2Int c = movement.Cell;

            if (c != lastCell)
            {
                lastCell = c;

                if (bleedStacks > 0)
                {
                    Pulse(StatusIconType.Bleed);

                    if (s.bleedEffect)
                    {
                        Destroy(
                            Instantiate(
                                s.bleedEffect,
                                transform.position,
                                Quaternion.identity),
                            1.5f);
                    }

                    PlayStatusSound(bleedTickSFX, 1f, 0.05f);

                    // Consume one stack for this movement.
                    bleedStacks--;

                    enemy.Hit(
                        transform.position,
                        s.BleedDamage);

                    if (enemy.IsDead)
                        return;

                    // Refresh the displayed stack number immediately.
                    if (bleedStacks > 0)
                        Show(StatusIconType.Bleed, 1f, -1f, bleedStacks);
                    else
                        Hide(StatusIconType.Bleed);
                }
            }
        }

        // Poison: steady ticks, moving or not.
        if (now < poisonUntil)
        {
            if (now >= nextPoisonTick)
            {
                nextPoisonTick = now + s.poisonTickInterval;

                Pulse(StatusIconType.Poison);
                PlayStatusSound(poisonTickSFX, 1f, 0.2f);

                enemy.Hit(
                    transform.position,
                    s.PoisonDamage);

                if (enemy.IsDead)
                    return;
            }
        }
        else if (poisonVisual)
        {
            Destroy(poisonVisual);
            poisonVisual = null;
        }

        // Frost fades if it isn't refreshed.
        if (frost > 0f && now >= frostWindowUntil)
            frost = 0f;
    }
}
