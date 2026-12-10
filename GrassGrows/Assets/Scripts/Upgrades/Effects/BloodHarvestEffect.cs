using UnityEngine;
public class BloodHarvestEffect : MonoBehaviour
{
    PlayerController player; float chance; int heal;
    private GameObject regenerationEffect;
    private AudioClip harvestSFX;
    void Awake() { player = GetComponent<PlayerController>(); }
    void OnEnable() { Enemy.AnyEnemyDied += OnEnemyDied; }
    void OnDisable() { Enemy.AnyEnemyDied -= OnEnemyDied; }
    public void Configure(float chance, int heal, GameObject regenerationEffect, AudioClip harvestSFX) { this.chance = chance; this.heal = heal; this.regenerationEffect = regenerationEffect; this.harvestSFX = harvestSFX; }
    void OnEnemyDied(Enemy e)
    {
        if (player && Random.value < chance)
        {
            player.RestoreHealth(heal);
            if (AudioManager.Instance) AudioManager.Instance.PlaySound(harvestSFX, 0.45f, 0.1f);
            GameObject go = Instantiate(regenerationEffect, player.transform.position, Quaternion.identity);
        }
    }
}
