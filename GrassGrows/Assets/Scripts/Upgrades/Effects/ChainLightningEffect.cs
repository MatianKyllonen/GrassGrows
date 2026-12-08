using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainLightningEffect : MonoBehaviour
{
    private PlayerController player;

    private int jumps, damage;
    private float range;
    private float bounceDelay = 0.15f;

    private GameObject visual;
    private AudioClip lightningSFX;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (player)
            player.onAttackEnemyHit += OnHit;
    }

    private void OnDisable()
    {
        if (player)
            player.onAttackEnemyHit -= OnHit;
    }

    public void Configure(
        int jumps,
        int damage,
        float range,
        GameObject visual,
        AudioClip lightning,
        float bounceDelay = 0.1f)
    {
        this.jumps = jumps;
        this.damage = damage;
        this.range = range;
        this.visual = visual;
        this.lightningSFX = lightning;
        this.bounceDelay = bounceDelay;
    }

    private void OnHit(Enemy first)
    {
        if (!first || first.IsDead || jumps <= 0)
            return;

        StartCoroutine(ChainLightning(first));
    }

    private IEnumerator ChainLightning(Enemy first)
    {
        var hit = new HashSet<Enemy> { first };

        Vector3 from = first.transform.position;

        for (int i = 0; i < jumps; i++)
        {
            // Wait before the next bounce.
            yield return new WaitForSeconds(bounceDelay);

            Enemy best = FindNearestEnemy(from, hit);

            if (!best)
                break;

            hit.Add(best);

            // Update the starting position for the next bounce.
            from = best.transform.position;

            // Damage the new enemy.
            best.Hit(first.transform.position, damage);

            // Spawn lightning visual.
            if (visual)
            {
                GameObject fx = Instantiate(
                    visual,
                    from,
                    Quaternion.identity
                );

                Destroy(fx, 0.8f);
            }

            // Play lightning sound.
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(lightningSFX, 0.15f);
        }
    }

    private Enemy FindNearestEnemy(Vector3 from, HashSet<Enemy> hit)
    {
        Enemy best = null;

        float worldRange = range * (player.board ? player.board.cellSize : 1f);
        float bestD = worldRange * worldRange;

        foreach (var e in FindObjectsByType<Enemy>())
        {
            if (!e || e.IsDead || hit.Contains(e))
                continue;

            float d = (e.transform.position - from).sqrMagnitude;

            if (d <= bestD)
            {
                bestD = d;
                best = e;
            }
        }

        return best;
    }
}