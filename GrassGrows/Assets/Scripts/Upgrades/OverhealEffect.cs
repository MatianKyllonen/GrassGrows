using UnityEngine;

public class OverhealEffect : MonoBehaviour
{
    private PlayerController player;
    private int pointsPerOverflow = 1;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onHealOverflow += OnOverflow; }
    private void OnDisable() { if (player) player.onHealOverflow -= OnOverflow; }

    public void Configure(int points) => pointsPerOverflow = Mathf.Max(1, points);

    private void OnOverflow(int overflow)
    {
        TemporaryHealth.GetOrAdd(player).Add(overflow * pointsPerOverflow);
    }
}
