using Unity.Mathematics;
using UnityEngine;
public class RegenerationEffect : MonoBehaviour
{
    PlayerController player; float interval, timer;
    public GameObject regenerationEffect;
    void Awake() { player = GetComponent<PlayerController>(); }
    void Update()
    {
        if (!player || player.IsDead || player.Health >= player.maxHealth) { timer = 0; return; }
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            GameObject go = Instantiate(regenerationEffect, player.transform.position, quaternion.identity);
            Destroy(go, 1f);
            timer = 0; player.RestoreHealth(1);
        }
    }
    public void Configure(float interval, GameObject regenerationEffect) { this.interval = interval; this.regenerationEffect = regenerationEffect; }
}
