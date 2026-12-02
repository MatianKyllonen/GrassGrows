using UnityEngine;
public class BloodHarvestEffect : MonoBehaviour
{
    PlayerController player; float chance; int heal;
    private GameObject regenerationEffect;
    void Awake() { player = GetComponent<PlayerController>(); }
    void OnEnable() { Enemy.AnyEnemyDied += OnEnemyDied; }
    void OnDisable() { Enemy.AnyEnemyDied -= OnEnemyDied; }
    public void Configure(float chance, int heal, GameObject regenerationEffect) { this.chance = chance; this.heal = heal; this.regenerationEffect = regenerationEffect; }
    void OnEnemyDied(Enemy e)
    {
        if (player && Random.value < chance)
        {
            player.RestoreHealth(heal);
            GameObject go = Instantiate(regenerationEffect, player.transform.position, Quaternion.identity);
        }
    }
}
