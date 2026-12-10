using UnityEngine;

public class OverkillEffect : MonoBehaviour
{
    private static int depth;

    private PlayerController player;
    private float fraction = 0.5f;
    private int radius = 1;
    private GameObject visual;
    private GameObject upgradeVisual;
    private AudioClip overkillSFX;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() => Enemy.AnyEnemyOverkilled += OnOverkill;
    private void OnDisable() => Enemy.AnyEnemyOverkilled -= OnOverkill;

    public void Configure(float fraction, int radius, GameObject visual, GameObject upgradeVisual, AudioClip overkillSFX)
    {
        this.fraction = fraction;
        this.radius = radius;
        this.visual = visual;
        this.upgradeVisual = upgradeVisual;
        this.overkillSFX = overkillSFX;
    }

    private void OnOverkill(Enemy dead, int excess)
    {
        if (depth >= 3 || !player) return;

        int damage = Mathf.CeilToInt(excess * fraction);
        if (damage <= 0) return;

        Vector2Int centre = player.board.WorldToCell(dead.transform.position);

        depth++;
        for (int x = -radius; x <= radius; x++)
            for (int y = -radius; y <= radius; y++)
            {
                if (x == 0 && y == 0) continue;
                UpgradeEffectUtility.DamageCell(player, centre + new Vector2Int(x, y), damage);
            }
        depth--;

        if (AudioManager.Instance) AudioManager.Instance.PlaySound(overkillSFX, 0.6f, 0.08f);

        if (radius > 1)
            UpgradeEffectUtility.SpawnShockwave(player, centre, upgradeVisual);
        else
            UpgradeEffectUtility.SpawnShockwave(player, centre, visual);
    }
}
