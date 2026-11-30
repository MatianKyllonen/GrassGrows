using UnityEngine;
public class ShadowCloneEffect : MonoBehaviour
{
    PlayerController player; float damageFraction; GameObject cloneVisual;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onAttackEnemyHit += RepeatAttack;}
    void OnDisable(){if(player) player.onAttackEnemyHit -= RepeatAttack;}
    public void Configure(float damageFraction,GameObject visual)
    {this.damageFraction=damageFraction;cloneVisual=visual;}
    void RepeatAttack(Enemy target)
    {
        if(!player || !target || target.IsDead) return;
        target.Hit(player.transform.position,Mathf.Max(1,Mathf.RoundToInt(player.attackDamage*damageFraction)));
        if(cloneVisual){var fx=Instantiate(cloneVisual,player.transform.position,Quaternion.identity);Destroy(fx,.35f);}
    }
}
