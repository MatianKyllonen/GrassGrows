using UnityEngine;
public class ExplosiveDashEffect : MonoBehaviour
{
    PlayerController player; int damage, radius; GameObject visual;
    void Awake() { player = GetComponent<PlayerController>(); }
    void OnEnable() { if (player) player.onDashEnded += OnDashEnd; }
    void OnDisable() { if (player) player.onDashEnded -= OnDashEnd; }
    public void Configure(int damage, int radius, GameObject visual) { this.damage = damage; this.radius = radius; this.visual = visual; }
    void OnDashEnd(Vector2Int cell) { UpgradeEffectUtility.DamageArea(player, cell, radius, damage); UpgradeEffectUtility.SpawnShockwave(player, cell, visual); FindAnyObjectByType<SmoothCamera2D>().ShakeCamera(0.4f, 0.2f, 25); }
}
