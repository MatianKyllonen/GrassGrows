
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public int maxHealth = 1;
    public int xpValue = 10;

    public bool IsDead => health <= 0;

    public UnityEvent onHit;
    public UnityEvent onDeath;

    public bool immovable = false;

    // Events used by upgrade effects.
    public static event System.Action<Enemy> AnyEnemyDied;
    public static event System.Action<Enemy, int> AnyEnemyHit;
    public static event System.Action<Enemy, int> AnyEnemyOverkilled;

    public int health;

    private SpriteRenderer spriteRenderer;
    private EnemyMovement movement;

    [Header("Hit Flash")]
    public float hitFlashDuration = 0.1f;

    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;

    private static readonly int FlashAmountID =
        Shader.PropertyToID("_FlashAmount");

    [Header("Effects")]
    public GameObject boomEffect;
    public GameObject damageIndicator;
    public GameObject stunEffect;

    [Header("Pin")]
    [Tooltip("Movement multiplier while pinned. 0.75 = 75% movement speed.")]
    [Range(0.1f, 1f)]
    public float pinMovementMultiplier = 0.75f;

    [Header("Audio")]
    public AudioClip hurtSFX;
    public AudioClip deathSFX;
    public AudioClip stunSFX;

    private void Awake()
    {
        health = maxHealth;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        movement = GetComponent<EnemyMovement>();

        propertyBlock = new MaterialPropertyBlock();
    }

    // ---------- Damage ----------

    public void Hit(Vector2 from, int damage)
    {
        if (IsDead || damage <= 0)
            return;

        damage = DamageModifiers.Apply(damage);

        int previousHealth = health;

        // Calculate excess damage before reducing health.
        int excessDamage = Mathf.Max(0, damage - previousHealth);

        health -= damage;

        // Notify upgrade effects that this enemy was hit.
        AnyEnemyHit?.Invoke(this, damage);

        // Damage indicator.
        if (damageIndicator)
        {
            GameObject indicator = Instantiate(
                damageIndicator,
                transform.position,
                Quaternion.identity
            );

            DamageIndicator damageText =
                indicator.GetComponent<DamageIndicator>();

            if (damageText)
                damageText.SetDamageText(damage, "-");
        }


        onHit?.Invoke();

        // Hit flash.
        if (spriteRenderer != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(HitFlash());
        }

        // Death and overkill.
        if (health <= 0)
        {
            Die(excessDamage);
        }


        // Hurt sound.
        if (hurtSFX && AudioManager.Instance)
        {
            AudioManager.Instance.PlaySound(hurtSFX, 0.5f);
        }
    }

    // ---------- Status Effects ----------

    public void ApplySlow(float slowAmount, float duration)
    {
        if (IsDead || movement == null)
            return;

        movement.ApplySlow(slowAmount, duration);
    }

    public void ApplyStun(float duration)
    {
        if (IsDead || movement == null || immovable)
            return;

        if (stunEffect)
        {
            GameObject go = Instantiate(
                stunEffect,
                transform.position,
                Quaternion.identity
            );

            go.transform.SetParent(transform);
            Destroy(go, duration);
        }


        if (stunSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(stunSFX, 0.65f, 0.12f);

        movement.ApplyStun(duration);
    }

    // ---------- Hit Flash ----------

    private IEnumerator HitFlash()
    {
        float elapsed = 0f;

        while (elapsed < hitFlashDuration)
        {
            float amount = 1f - (elapsed / hitFlashDuration);

            spriteRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetFloat(FlashAmountID, amount);
            spriteRenderer.SetPropertyBlock(propertyBlock);

            elapsed += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(FlashAmountID, 0f);
        spriteRenderer.SetPropertyBlock(propertyBlock);

        flashCoroutine = null;
    }

    // ---------- Death ----------

    private void Die(int excessDamage)
    {
        if (IsDead == false)
            return;

        if (boomEffect)
        {
            GameObject boom = Instantiate(
                boomEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(boom, 2f);
        }

        if (deathSFX && AudioManager.Instance)
            AudioManager.Instance.PlaySound(deathSFX, 1f, 0.03f);

        if (PlayerProgression.Instance)
            PlayerProgression.Instance.AddXP(xpValue);

        onDeath?.Invoke();

        AnyEnemyDied?.Invoke(this);

        // Notify Overkill after the normal death event.
        if (excessDamage > 0)
        {
            AnyEnemyOverkilled?.Invoke(this, excessDamage);
        }

        Destroy(gameObject);
    }
}
