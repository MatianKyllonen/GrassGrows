using UnityEngine;
public class HealingFlameEffect : MonoBehaviour
{
    PlayerController player; FireTile firePrefab; float duration; int damage; int radius;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onHealed.AddListener(OnHealed);}
    void OnDisable(){if(player) player.onHealed.RemoveListener(OnHealed);}
    public void Configure(FireTile prefab,float duration,int damage,int radius)
    {firePrefab=prefab;this.duration=duration;this.damage=damage;this.radius=radius;}
    void OnHealed()
    {
        if(!player || !firePrefab) return;
        // A square ring around the player; inner cells are intentionally left empty.
        for(int x=-radius;x<=radius;x++)
        for(int y=-radius;y<=radius;y++)
        {
            if(Mathf.Max(Mathf.Abs(x),Mathf.Abs(y))!=radius) continue;
            UpgradeEffectUtility.SpawnFireTile(player,firePrefab,player.Cell+new Vector2Int(x,y),duration,damage);
        }
    }
}
