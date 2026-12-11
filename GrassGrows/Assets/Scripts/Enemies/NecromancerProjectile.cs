
using UnityEngine;

public class NecromancerProjectile : MonoBehaviour
{
    private PlayerController player;

    private float speed;
    private int damage;
    private bool ready;

    private Vector2 direction;
    private Vector2 lockedDirection;

    private float homingDelayTimer;
    private float homingTimer;

    private bool isHoming;
    private bool homingFinished;

    [Header("Projectile")]
    public float hitRadius = 0.2f;
    public float lifetime = 8f;

    [Header("Homing")]
    [Tooltip("Time before the projectile starts tracking the player.")]
    public float homingDelay = 0.5f;

    [Tooltip("How long the projectile actively tracks the player.")]
    public float homingDuration = 1.0f;

    [Tooltip("How quickly the projectile turns towards the player.")]
    public float turnSpeed = 180f;

    [Header("Audio")]
    public AudioClip hitPlayerSFX;
    public AudioClip impactSFX;

    public void Init(
        PlayerController player,
        float speed,
        int damage)
    {
        this.player = player;
        this.speed = speed;
        this.damage = damage;

        // Initially aim towards the player's current position.
        Vector2 toPlayer =
            player.transform.position - transform.position;

        direction = toPlayer.sqrMagnitude > 0.001f
            ? toPlayer.normalized
            : Vector2.right;

        lockedDirection = direction;

        homingDelayTimer = homingDelay;
        homingTimer = 0f;

        isHoming = false;
        homingFinished = false;

        ready = true;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (!ready)
            return;

        if (!player || player.IsDead)
        {
            DestroyProjectile();
            return;
        }

        // Wait before enabling homing.
        if (!isHoming && !homingFinished)
        {
            homingDelayTimer -= Time.deltaTime;

            if (homingDelayTimer <= 0f)
                isHoming = true;
        }

        // Actively track the player for a limited time.
        if (isHoming)
        {
            homingTimer += Time.deltaTime;

            // Stop homing after the configured duration.
            if (homingTimer >= homingDuration)
            {
                isHoming = false;
                homingFinished = true;

                lockedDirection = direction;
            }
        }

        // Continue moving in the last direction after homing ends.
        transform.position +=
            (Vector3)direction * speed * Time.deltaTime;

        // Check whether we have reached the player.
        if (Vector2.Distance(
            transform.position,
            player.transform.position
        ) <= hitRadius)
        {
            HitPlayer();
        }
    }

    private void HitPlayer()
    {
        if (!ready)
            return;

        bool canHit =
            player &&
            !player.IsDead &&
            !player.IsDashing &&
            !player.IsInvincible;

        if (canHit)
        {
            player.TakeHit();

            if (hitPlayerSFX && AudioManager.Instance)
                AudioManager.Instance.PlaySound(
                    hitPlayerSFX, 0.55f, 0.05f
                );
        }
        else
        {
            if (impactSFX && AudioManager.Instance)
                AudioManager.Instance.PlaySound(
                    impactSFX, 0.2f, 0.1f
                );
        }

        DestroyProjectile();
    }

    private void DestroyProjectile()
    {
        ready = false;
        Destroy(gameObject);
    }
}
