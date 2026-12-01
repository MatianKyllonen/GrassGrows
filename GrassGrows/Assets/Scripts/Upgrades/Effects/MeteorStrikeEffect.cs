
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorStrikeEffect : MonoBehaviour
{
    PlayerController player;
    int required, damage, radius, landedAttacks;
    GameObject meteor;

    [Header("Meteor Fall")]
    private float meteorSpawnHeight = 20f;
    private float meteorFallSpeed = 19f;
    public float meteorImpactDelay = 0.1f;

    void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    void OnEnable()
    {
        if (player)
            player.onAttackLanded += OnAttackLanded;
    }

    void OnDisable()
    {
        if (player)
            player.onAttackLanded -= OnAttackLanded;
    }

    public void Configure(int required, int damage, int radius, GameObject meteor)
    {
        this.required = required;
        this.damage = damage;
        this.radius = radius;
        this.meteor = meteor;
    }

    void OnAttackLanded()
    {
        if (++landedAttacks < required)
            return;

        landedAttacks = 0;

        var all = FindObjectsOfType<Enemy>();
        var enemies = new List<Enemy>();

        foreach (var enemy in all)
        {
            if (enemy && !enemy.IsDead)
                enemies.Add(enemy);
        }

        if (enemies.Count == 0)
            return;

        var target = enemies[Random.Range(0, enemies.Count)];

        Vector2 targetPosition = target.transform.position;
        Vector2 spawnPosition = targetPosition + Vector2.up * meteorSpawnHeight;

        if (meteor)
        {
            StartCoroutine(FallMeteor(
                spawnPosition,
                targetPosition
            ));
        }
        else
        {
            DealMeteorDamage(targetPosition);
        }
    }

    IEnumerator FallMeteor(Vector2 spawnPosition, Vector2 targetPosition)
    {
        GameObject fx = Instantiate(
            meteor,
            spawnPosition,
            Quaternion.identity
        );

        while (fx && Vector2.Distance(fx.transform.position, targetPosition) > 0.05f)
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

        DealMeteorDamage(targetPosition);

        if (fx)
        {
            yield return new WaitForSeconds(meteorImpactDelay);

            if (fx)
                Destroy(fx, 0.2f);
        }
    }

    void DealMeteorDamage(Vector2 targetPosition)
    {
        UpgradeEffectUtility.DamageArea(
            player,
            player.board.WorldToCell(targetPosition),
            radius,
            damage
        );
    }
}
