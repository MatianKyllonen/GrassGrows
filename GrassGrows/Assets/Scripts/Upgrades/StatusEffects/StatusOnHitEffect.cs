using UnityEngine;

// One component on the player that applies whichever statuses you own when an attack hits.
// Bleed, Poison and Frost sources each just set their own number.
public class StatusOnHitEffect : MonoBehaviour
{
    private PlayerController player;

    private float bleedChance;
    private float poisonChance;
    private float frostBuildup;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onAttackEnemyHit += OnHit; }
    private void OnDisable() { if (player) player.onAttackEnemyHit -= OnHit; }

    public static StatusOnHitEffect GetOrAdd(PlayerController p)
    {
        if (!p.TryGetComponent(out StatusOnHitEffect fx))
            fx = p.gameObject.AddComponent<StatusOnHitEffect>();
        return fx;
    }

    public void SetBleed(float chance) => bleedChance = chance;
    public void SetPoison(float chance) => poisonChance = chance;
    public void SetFrost(float buildupPerHit) => frostBuildup = buildupPerHit;

    private void OnHit(Enemy e)
    {
        if (!e || e.IsDead) return;
        if (bleedChance <= 0f && poisonChance <= 0f && frostBuildup <= 0f) return;

        var status = EnemyStatus.Of(e);

        // Pass the clips directly into the enemy status component. The damage ticks happen
        // later on the enemy, so they must retain the clip that was assigned by the upgrade.
        if (bleedChance > 0f && Random.value < bleedChance)
            status.ApplyBleed(player.bleedTickSFX);

        if (poisonChance > 0f && Random.value < poisonChance)
            status.ApplyPoison(player.poisonTickSFX);

        if (frostBuildup > 0f)
            status.AddFrost(frostBuildup, player.frostBuildSFX, player.freezeSFX);
    }
}
