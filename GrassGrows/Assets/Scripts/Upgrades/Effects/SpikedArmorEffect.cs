using UnityEngine;

public class SpikedArmorEffect : MonoBehaviour
{
    private PlayerController player;
    private int damage = 5;
    private AudioClip retaliationSFX;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onHit.AddListener(OnHit); }
    private void OnDisable() { if (player) player.onHit.RemoveListener(OnHit); }

    public void Configure(int damage, AudioClip retaliationSFX) { this.damage = damage; this.retaliationSFX = retaliationSFX; }

    private void OnHit()
    {
        var hits = Physics2D.OverlapBoxAll(
            player.transform.position,
            Vector2.one * player.board.cellSize * 1.1f,
            0f,
            player.enemyMask);

        bool hitAny = false;
        foreach (var h in hits)
            if (h.TryGetComponent<IDamageable>(out var d))
            {
                d.Hit(player.transform.position, damage);
                hitAny = true;
            }
        if (hitAny && AudioManager.Instance) AudioManager.Instance.PlaySound(retaliationSFX, 0.5f, 0.1f);
    }
}
