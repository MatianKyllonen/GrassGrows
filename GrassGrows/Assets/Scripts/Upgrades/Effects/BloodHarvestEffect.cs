using UnityEngine;
public class BloodHarvestEffect : MonoBehaviour
{
    PlayerController player; float chance; int heal;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){Enemy.AnyEnemyDied += OnEnemyDied;}
    void OnDisable(){Enemy.AnyEnemyDied -= OnEnemyDied;}
    public void Configure(float chance,int heal){this.chance=chance;this.heal=heal;}
    void OnEnemyDied(Enemy e){if(player && Random.value<chance) player.RestoreHealth(heal);}
}
