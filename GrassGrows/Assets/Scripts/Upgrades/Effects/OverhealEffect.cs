
using UnityEngine;

public class OverhealEffect : MonoBehaviour
{
    private PlayerController player;
    private TemporaryHealth temporaryHealth;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (!player)
            player = GetComponent<PlayerController>();

        if (player)
            player.onHealOverflow += OnOverflow;
    }

    private void OnDisable()
    {
        if (player)
            player.onHealOverflow -= OnOverflow;
    }

    public void Configure(int cap)
    {
        if (!player)
            player = GetComponent<PlayerController>();

        temporaryHealth = TemporaryHealth.GetOrAdd(player);
        temporaryHealth.maxPoints = Mathf.Max(0, cap);

        // Remove excess points if the cap is reduced.
        while (temporaryHealth.Points > temporaryHealth.maxPoints)
            temporaryHealth.Absorb();
    }

    private void OnOverflow(int overflow)
    {
        if (overflow <= 0 || !player)
            return;

        if (!temporaryHealth)
            temporaryHealth = TemporaryHealth.GetOrAdd(player);

        int available = temporaryHealth.maxPoints - temporaryHealth.Points;

        if (available > 0)
            temporaryHealth.Add(Mathf.Min(overflow, available));
    }
}
