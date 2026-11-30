using UnityEngine;
public class RegenerationEffect : MonoBehaviour
{
    PlayerController player; float interval,timer;
    void Awake(){player=GetComponent<PlayerController>();}
    void Update()
    {
        if(!player || player.IsDead || player.Health>=player.maxHealth) {timer=0;return;}
        timer+=Time.deltaTime;
        if(timer>=interval){timer=0;player.RestoreHealth(1);}
    }
    public void Configure(float interval){this.interval=interval;}
}
