using UnityEngine;

public class ExplosiveDashEffect : MonoBehaviour
{
    private PlayerController player;

    private int damage;
    private int radius;

    private GameObject visual;
    private AudioClip explosionSFX;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player)
            player.onDashEnded += OnDashEnd;
    }

    private void OnDisable()
    {
        if (player)
            player.onDashEnded -= OnDashEnd;
    }

    public void Configure(
        int damage,
        int radius,
        GameObject visual,
        AudioClip explosionSFX)
    {
        this.damage = damage;
        this.radius = radius;
        this.visual = visual;
        this.explosionSFX = explosionSFX;
    }

    private void OnDashEnd(Vector2Int cell)
    {
        UpgradeEffectUtility.DamageArea(player, cell, radius, damage);
        UpgradeEffectUtility.SpawnShockwave(player, cell, visual);

        AudioManager.Instance?.PlaySound(explosionSFX, 0.15f);

        SmoothCamera2D camera = FindAnyObjectByType<SmoothCamera2D>();

        if (camera != null)
            camera.ShakeCamera(0.25f, 0.25f, 25);
    }
}