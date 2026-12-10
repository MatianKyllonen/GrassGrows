using UnityEngine;

public class ChargedPulseEffect : MonoBehaviour
{
    private PlayerController player;
    private float interval = 0.6f, timer;
    private int damage = 1;
    private GameObject visual;
    private AudioClip pulseSFX;

    private void Awake() => player = GetComponent<PlayerController>();

    public void Configure(float interval, int damage, GameObject visual, AudioClip pulseSFX)
    {
        this.interval = interval;
        this.damage = damage;
        this.visual = visual;
        this.pulseSFX = pulseSFX;
    }

    private void Update()
    {
        if (!player || player.IsDead || !player.IsCharging)
        {
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
        float wait = Mathf.Lerp(interval, interval * 0.5f, player.ChargeProgress);   // faster as it fills

        if (timer >= wait)
        {
            timer = 0f;
            UpgradeEffectUtility.DamageArea(player, player.Cell, 1, damage);
            UpgradeEffectUtility.SpawnShockwave(player, player.Cell, visual);
            if (AudioManager.Instance) AudioManager.Instance.PlaySound(pulseSFX, 0.35f, 0.12f);
        }
    }
}
