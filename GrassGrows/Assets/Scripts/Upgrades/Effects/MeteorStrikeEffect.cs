using UnityEngine;
public class MeteorStrikeEffect : MonoBehaviour
{
    PlayerController player; int required, damage, radius, landedAttacks; GameObject meteor;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onAttackLanded += OnAttackLanded;}
    void OnDisable(){if(player) player.onAttackLanded -= OnAttackLanded;}
    public void Configure(int required,int damage,int radius,GameObject meteor)
    {this.required=required;this.damage=damage;this.radius=radius;this.meteor=meteor;}
    void OnAttackLanded()
    {
        if(++landedAttacks<required) return;
        landedAttacks=0;
        var all=FindObjectsOfType<Enemy>();
        var enemies=new System.Collections.Generic.List<Enemy>();
        foreach(var enemy in all) if(enemy && !enemy.IsDead) enemies.Add(enemy);
        if(enemies.Count==0) return;
        var target=enemies[Random.Range(0,enemies.Count)];
        if(meteor){var fx=Instantiate(meteor,target.transform.position,Quaternion.identity);Destroy(fx,2f);}
        UpgradeEffectUtility.DamageArea(player,player.board.WorldToCell(target.transform.position),radius,damage);
    }
}
