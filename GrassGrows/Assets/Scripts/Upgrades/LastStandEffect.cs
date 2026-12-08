using UnityEngine;

public class LastStandEffect : MonoBehaviour
{
    private PlayerController player;
    private float multiplier = 2f, applied = 1f;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnDisable() => DamageModifiers.Remove(this);

    public void Configure(float multiplier) => this.multiplier = multiplier;

    private void Update()
    {
        float m = player && !player.IsDead && player.Health <= 1 ? multiplier : 1f;
        if (Mathf.Approximately(m, applied)) return;

        applied = m;
        DamageModifiers.Set(this, m);
    }
}
