using UnityEngine;

public class CheckmateEffect : MonoBehaviour
{
    private PlayerController player;
    private int damage = 3, radius = 1;
    private GameObject markPrefab, explosionPrefab;
    private AudioClip checkmateSFX;

    private Enemy marked;
    private GameObject markVisual;

    private void Awake() => player = GetComponent<PlayerController>();

    private void OnEnable()
    {
        player.onAttackEnemyHit += OnAttackHit;
        Enemy.AnyEnemyDied += OnDied;
    }

    private void OnDisable()
    {
        if (player) player.onAttackEnemyHit -= OnAttackHit;
        Enemy.AnyEnemyDied -= OnDied;
    }

    public void Configure(int damage, int radius, GameObject mark, GameObject explosion, AudioClip checkmateSFX)
    {
        this.damage = damage;
        this.radius = radius;
        markPrefab = mark;
        explosionPrefab = explosion;
        this.checkmateSFX = checkmateSFX;
    }

    private void OnAttackHit(Enemy e)
    {
        if (!e || e.IsDead || e == marked) return;

        ClearMark();
        marked = e;

        // The mark shows up in the status icon row above the enemy
        StatusEffectDisplay.Of(e).SetIcon(StatusIconType.Checkmate);

        // markPrefab is now optional: an extra world effect on top of the icon
        if (markPrefab)
            markVisual = Instantiate(markPrefab, e.transform.position, Quaternion.identity, e.transform);
    }

    private void OnDied(Enemy e)
    {
        if (e != marked) return;

        bool byDash = player.IsDashing;
        ClearMark();
        if (!byDash) return;

        Vector2Int c = player.board.WorldToCell(e.transform.position);
        UpgradeEffectUtility.DamageArea(player, c, radius, damage);
        if (AudioManager.Instance) AudioManager.Instance.PlaySound(checkmateSFX, 0.65f, 0.08f);
        UpgradeEffectUtility.SpawnShockwave(player, c, explosionPrefab);
        player.RefreshDashCooldown();
    }

    private void ClearMark()
    {
        if (markVisual) Destroy(markVisual);

        if (marked && marked.TryGetComponent<StatusEffectDisplay>(out var display))
            display.RemoveIcon(StatusIconType.Checkmate);

        markVisual = null;
        marked = null;
    }
}
