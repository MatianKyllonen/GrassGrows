using UnityEngine;
public class FrostStrikeEffect : MonoBehaviour
{
    PlayerController player; float chance, duration, slow;
    void Awake(){ player=GetComponent<PlayerController>(); }
    void OnEnable(){ if(player) player.onAttackEnemyHit += OnHit; }
    void OnDisable(){ if(player) player.onAttackEnemyHit -= OnHit; }
    public void Configure(float chance,float duration,float slow){this.chance=chance;this.duration=duration;this.slow=slow;}
    void OnHit(Enemy e){ if(e && Random.value<chance) e.ApplySlow(slow,duration); }
}
