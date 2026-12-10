
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorStrikeEffect : MonoBehaviour
{
    private PlayerController player;

    private int required;
    private int damage;
    private int radius;
    private int landedAttacks;

    private GameObject meteor;

    private FireTile fireTilePrefab;
    private float fireDuration;
    private int fireDamage;
    private AudioClip meteorImpactSFX;

    [Header("Meteor Fall")]
    [SerializeField] private float meteorSpawnHeight = 20f;
    [SerializeField] private float meteorFallSpeed = 19f;
    [SerializeField] private float meteorImpactDelay = 0.1f;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player)
            player.onAttackLanded += OnAttackLanded;
    }

    private void OnDisable()
    {
        if (player)
            player.onAttackLanded -= OnAttackLanded;
    }

    public void Configure(
        int required,
        int damage,
        int radius,
        GameObject meteor,
        FireTile fireTilePrefab,
        float fireDuration,
        int fireDamage,
        AudioClip meteorImpactSFX)
    {
        this.required = Mathf.Max(1, required);
        this.damage = damage;
        this.radius = Mathf.Max(0, radius);
        this.meteor = meteor;

        this.fireTilePrefab = fireTilePrefab;
        this.fireDuration = fireDuration;
        this.fireDamage = fireDamage;
        this.meteorImpactSFX = meteorImpactSFX;
    }

    private void OnAttackLanded()
    {
        if (++landedAttacks < required)
            return;

        landedAttacks = 0;

        Enemy[] all = FindObjectsByType<Enemy>();
        List<Enemy> enemies = new List<Enemy>();

        foreach (var enemy in all)
        {
            if (enemy && !enemy.IsDead)
                enemies.Add(enemy);
        }

        if (enemies.Count == 0)
            return;

        Enemy target = enemies[Random.Range(0, enemies.Count)];

        Vector2 targetPosition = target.transform.position;
        Vector2 spawnPosition = targetPosition + Vector2.up * meteorSpawnHeight;

        if (meteor)
        {
            StartCoroutine(FallMeteor(spawnPosition, targetPosition));
        }
        else
        {
            DealMeteorDamage(targetPosition);
        }
    }

    private IEnumerator FallMeteor(
        Vector2 spawnPosition,
        Vector2 targetPosition)
    {
        GameObject fx = Instantiate(
            meteor,
            spawnPosition,
            Quaternion.identity
        );

        while (fx &&
               Vector2.Distance(fx.transform.position, targetPosition) > 0.05f)
        {
            fx.transform.position = Vector2.MoveTowards(
                fx.transform.position,
                targetPosition,
                meteorFallSpeed * Time.deltaTime
            );

            yield return null;
        }

        if (fx)
            fx.transform.position = targetPosition;

        // Meteor impact
        DealMeteorDamage(targetPosition);

        if (fx)
        {
            yield return new WaitForSeconds(meteorImpactDelay);

            if (fx)
                Destroy(fx);
        }
    }

    private void DealMeteorDamage(Vector2 targetPosition)
    {
        if (!player || !player.board)
            return;

        if (AudioManager.Instance) AudioManager.Instance.PlaySound(meteorImpactSFX, 0.15f, 0.08f);

        Vector2Int center = player.board.WorldToCell(targetPosition);

        // Circular area using grid distance.
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                // Exclude the corner tiles outside the circle.
                if (x * x + y * y > radius * radius)
                    continue;

                Vector2Int cell = center + new Vector2Int(x, y);

                // Meteor impact damage
                UpgradeEffectUtility.DamageCell(
                    player,
                    cell,
                    damage
                );

                // Spawn or refresh a fire tile on the same cell.
                if (fireTilePrefab)
                {
                    UpgradeEffectUtility.SpawnFireTile(
                        player,
                        fireTilePrefab,
                        cell,
                        fireDuration,
                        fireDamage
                    );
                }
            }
        }
    }
}
