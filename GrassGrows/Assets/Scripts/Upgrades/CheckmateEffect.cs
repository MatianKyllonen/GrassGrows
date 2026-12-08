using UnityEngine;

public class CheckmateEffect : MonoBehaviour
{
    private PlayerController player;
    private int damage = 3, radius = 1;
    private GameObject markPrefab, explosionPrefab;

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

    public void Configure(int damage, int radius, GameObject mark, GameObject explosion)
    {
        this.damage = damage;
        this.radius = radius;
        markPrefab = mark;
        explosionPrefab = explosion;
    }

    private void OnAttackHit(Enemy e)
    {
        if (!e || e.IsDead || e == marked) return;

        ClearMark();
        marked = e;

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
        UpgradeEffectUtility.SpawnShockwave(player, c, explosionPrefab);
        FindAnyObjectByType<SmoothCamera2D>().ShakeCamera(0.4f, 0.2f, 25);
        player.RefreshDashCooldown();
    }

    private void ClearMark()
    {
        if (markVisual) Destroy(markVisual);
        markVisual = null;
        marked = null;
    }
}
