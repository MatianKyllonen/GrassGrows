
using UnityEngine;

public class SecondChanceEffect : MonoBehaviour
{
    private PlayerController player;
    private bool used;

    public bool IsAvailable => !used;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (!player)
            player = GetComponent<PlayerController>();

        if (player)
            player.onBeforeFatalHit += PreventFatalHit;
    }

    private void OnDisable()
    {
        if (player)
            player.onBeforeFatalHit -= PreventFatalHit;
    }

    private bool PreventFatalHit()
    {
        if (used)
            return false;

        used = true;

        player.SetHealthAfterSecondChance(1);

        return true;
    }
}
