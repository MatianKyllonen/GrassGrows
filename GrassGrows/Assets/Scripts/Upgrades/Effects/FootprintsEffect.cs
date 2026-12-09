using UnityEngine;

public class FootprintsEffect : MonoBehaviour
{
    private PlayerController player;
    private FireTile prefab;
    private float duration;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onStepFinished += OnStep; }
    private void OnDisable() { if (player) player.onStepFinished -= OnStep; }

    public void Configure(FireTile prefab, float duration)
    {
        this.prefab = prefab;
        this.duration = duration;
    }

    // Lights the square you just left
    private void OnStep(Vector2Int from, Vector2Int to)
    {
        int baseDmg = FireStats.CurrentDamage;
        int halfDmg = Mathf.Max(1, Mathf.RoundToInt(baseDmg / 2f));
        int extraDamage = halfDmg - baseDmg; // Negative offset so total == halfDmg

        UpgradeEffectUtility.SpawnFireTile(player, prefab, from, duration, extraDamage);
    }
}
