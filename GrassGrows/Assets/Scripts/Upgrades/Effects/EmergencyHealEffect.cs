using UnityEngine;

public class EmergencyHealEffect : MonoBehaviour
{
    private PlayerController player;
    private float threshold = 0.25f;
    private int healAmount = 1;
    private GameObject effect;
    private AudioClip emergencyHealSFX;

    private bool used;
    private int lastHealth;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        lastHealth = player.Health;
    }

    private void OnEnable()
    {
        player.onHealthChanged.AddListener(OnHealth);
        if (PlayerProgression.Instance)
            PlayerProgression.Instance.onLevelChanged.AddListener(OnLevel);
    }

    private void OnDisable()
    {
        if (player) player.onHealthChanged.RemoveListener(OnHealth);
        if (PlayerProgression.Instance)
            PlayerProgression.Instance.onLevelChanged.RemoveListener(OnLevel);
    }

    public void Configure(float threshold, int heal, GameObject effect, AudioClip emergencyHealSFX)
    {
        this.threshold = threshold;
        healAmount = heal;
        this.effect = effect;
        this.emergencyHealSFX = emergencyHealSFX;
    }

    private void OnLevel(int level) => used = false;

    private void OnHealth(int current, int max)
    {
        bool dropped = current < lastHealth;
        lastHealth = current;

        if (!dropped || used || current <= 0 || current >= max) return;
        if (current > Mathf.Max(1, Mathf.CeilToInt(max * threshold))) return;

        used = true;
        player.RestoreHealth(healAmount);
        if (AudioManager.Instance) AudioManager.Instance.PlaySound(emergencyHealSFX, 0.75f, 0.1f);

        if (effect)
            Destroy(Instantiate(effect, player.transform.position, Quaternion.identity), 1.5f);
    }
}
