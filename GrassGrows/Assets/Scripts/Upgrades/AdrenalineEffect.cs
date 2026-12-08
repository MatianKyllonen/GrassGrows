using UnityEngine;

public class AdrenalineEffect : MonoBehaviour
{
    private PlayerController player;
    private float boost = 0.3f, duration = 2f, boostUntil;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onHit.AddListener(OnHit); }
    private void OnDisable() { if (player) player.onHit.RemoveListener(OnHit); }

    public void Configure(float boost, float duration)
    {
        this.boost = boost;
        this.duration = duration;
    }

    private void OnHit()
    {
        player.RefreshDashCooldown();
        boostUntil = Time.time + duration;
        player.SetSpeedModifier(this, 1f + boost);
    }

    private void Update()
    {
        if (boostUntil > 0f && Time.time >= boostUntil)
        {
            boostUntil = 0f;
            player.SetSpeedModifier(this, 1f);
        }
    }
}
