using UnityEngine;

public class PinEffect : MonoBehaviour
{
    private PlayerController player;
    private float duration = 0.8f;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onAttackEnemyHit += OnHit; }
    private void OnDisable() { if (player) player.onAttackEnemyHit -= OnHit; }

    public void Configure(float duration) => this.duration = duration;

    private void OnHit(Enemy e) { if (e) e.ApplyStun(duration); }
}
