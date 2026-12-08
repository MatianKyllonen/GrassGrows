using UnityEngine;

public class BloodPactEffect : MonoBehaviour
{
    private PlayerController player;
    private int attackPer = 4, dashPer = 1, killPer = 3;
    private int attackCount, dashCount, killCount;
    private bool dashHit;

    private void Awake() => player = GetComponent<PlayerController>();

    private void OnEnable()
    {
        player.onAttackEnemyHit += OnAttackHit;
        player.onDashed += OnDashStart;
        player.onDashEnded += OnDashEnd;
        Enemy.AnyEnemyHit += OnAnyHit;
        Enemy.AnyEnemyDied += OnKill;
    }

    private void OnDisable()
    {
        if (player)
        {
            player.onAttackEnemyHit -= OnAttackHit;
            player.onDashed -= OnDashStart;
            player.onDashEnded -= OnDashEnd;
        }
        Enemy.AnyEnemyHit -= OnAnyHit;
        Enemy.AnyEnemyDied -= OnKill;
    }

    public void Configure(int attackPer, int dashPer, int killPer)
    {
        this.attackPer = attackPer;
        this.dashPer = dashPer;
        this.killPer = killPer;
    }

    private static bool Tick(ref int counter, int per)
    {
        if (per <= 1) return true;
        if (++counter < per) return false;
        counter = 0;
        return true;
    }

    private void Give() => TemporaryHealth.GetOrAdd(player).Add(1);

    private void OnAttackHit(Enemy e) { if (Tick(ref attackCount, attackPer)) Give(); }
    private void OnKill(Enemy e) { if (Tick(ref killCount, killPer)) Give(); }

    private void OnDashStart(Vector2Int a, Vector2Int b) => dashHit = false;
    private void OnAnyHit(Enemy e, int dmg) { if (player.IsDashing) dashHit = true; }

    private void OnDashEnd(Vector2Int cell)
    {
        if (!dashHit) return;
        dashHit = false;
        if (Tick(ref dashCount, dashPer)) Give();
    }

    // Keeps max health at 1 even if another source raises it
    private void LateUpdate()
    {
        if (player && player.maxHealth > 1)
            player.AddMaxHealth(1 - player.maxHealth);
    }
}
