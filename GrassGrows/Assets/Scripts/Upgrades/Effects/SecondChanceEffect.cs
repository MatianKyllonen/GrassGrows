
using UnityEngine;

public class SecondChanceEffect : MonoBehaviour
{
    private PlayerController player;
    private bool used;
    private AudioClip blockHitSFX;

    public bool IsAvailable => !used;

    public void Configure(AudioClip clip) => blockHitSFX = clip;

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

        if (AudioManager.Instance)
            AudioManager.Instance.PlaySound(blockHitSFX, 1f, 0.05f);

        return true;
    }
}
