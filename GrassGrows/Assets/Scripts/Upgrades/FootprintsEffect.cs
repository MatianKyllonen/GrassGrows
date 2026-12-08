using UnityEngine;

public class FootprintsEffect : MonoBehaviour
{
    private PlayerController player;
    private FireTile prefab;
    private float duration;
    private int damage;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onStepFinished += OnStep; }
    private void OnDisable() { if (player) player.onStepFinished -= OnStep; }

    public void Configure(FireTile prefab, float duration, int damage)
    {
        this.prefab = prefab;
        this.duration = duration;
        this.damage = damage;
    }

    // Lights the square you just left
    private void OnStep(Vector2Int from, Vector2Int to)
    {
        UpgradeEffectUtility.SpawnFireTile(player, prefab, from, duration, damage);
    }
}
