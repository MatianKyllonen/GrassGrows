
using UnityEngine;

public class Grass : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite cutGrassSprite;

    [Header("Cutting Effects")]
    public AudioClip cutSFX;

    [Range(0f, 1f)]
    public float soundVolume = 0.7f;

    public GameObject cutParticlePrefab;
    public float particleLifetime = 2f;

    private bool hasBeenCut;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    public void Init()
    {
        hasBeenCut = false;
    }

    public void Cut()
    {
        if (hasBeenCut)
            return;

        hasBeenCut = true;

        // Stop the grass animation.
        if (animator)
        {
            animator.enabled = false;
        }

        // Change to the cut grass sprite.
        if (spriteRenderer && cutGrassSprite)
        {
            spriteRenderer.sprite = cutGrassSprite;
        }

        // Play cutting sound.
        if (cutSFX)
        {
            AudioSource.PlayClipAtPoint(
                cutSFX,
                transform.position,
                soundVolume
            );
        }

        // Spawn cutting particles.
        if (cutParticlePrefab)
        {
            GameObject particles = Instantiate(
                cutParticlePrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(particles, particleLifetime);
        }
    }
}
