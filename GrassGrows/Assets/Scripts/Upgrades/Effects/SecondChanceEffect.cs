using UnityEngine;
public class SecondChanceEffect : MonoBehaviour
{
    PlayerController player; bool used;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onBeforeFatalHit += PreventFatalHit;}
    void OnDisable(){if(player) player.onBeforeFatalHit -= PreventFatalHit;}
    bool PreventFatalHit()
    {
        if(used) return false;
        used=true;
        player.SetHealthAfterSecondChance(1);
        return true;
    }
}
