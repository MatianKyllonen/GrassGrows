using System.Collections.Generic;
using UnityEngine;
public class ChainLightningEffect : MonoBehaviour
{
    PlayerController player; int jumps, damage; float range; GameObject visual;
    void Awake() { player = GetComponent<PlayerController>(); }
    void OnEnable() { if (player) player.onAttackEnemyHit += OnHit; }
    void OnDisable() { if (player) player.onAttackEnemyHit -= OnHit; }
    public void Configure(int jumps, int damage, float range, GameObject visual)
    { this.jumps = jumps; this.damage = damage; this.range = range; this.visual = visual; }
    void OnHit(Enemy first)
    {
        if (!first || jumps <= 0) return;
        var hit = new HashSet<Enemy> { first }; Vector3 from = first.transform.position;
        for (int i = 0; i < jumps; i++)
        {
            Enemy best = null; float worldRange = range * (player.board ? player.board.cellSize : 1f); float bestD = worldRange * worldRange;
            foreach (var e in FindObjectsByType<Enemy>())
            {
                if (!e || e.IsDead || hit.Contains(e)) continue;
                float d = (e.transform.position - from).sqrMagnitude;
                if (d <= bestD) { bestD = d; best = e; }
            }
            if (!best) break;
            hit.Add(best); from = best.transform.position; best.Hit(first.transform.position, damage);
            if (visual) { var fx = Instantiate(visual, from, Quaternion.identity); Destroy(fx, .8f); }
        }
    }
}
