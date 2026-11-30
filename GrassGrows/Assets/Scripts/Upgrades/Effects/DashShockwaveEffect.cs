using UnityEngine;
public class DashShockwaveEffect : MonoBehaviour
{
    PlayerController player; int radius,knockback; GameObject visual;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onDashEnded += OnDashEnd;}
    void OnDisable(){if(player) player.onDashEnded -= OnDashEnd;}
    public void Configure(int radius,int knockback,GameObject visual){this.radius=radius;this.knockback=knockback;this.visual=visual;}
    void OnDashEnd(Vector2Int cell)
    {
        UpgradeEffectUtility.SpawnShockwave(player,cell,visual);
        Vector2 size=Vector2.one*(radius*2+1)*player.board.cellSize;
        foreach(var h in Physics2D.OverlapBoxAll(player.board.CellToWorld(cell),size,0f,player.enemyMask))
        {
            if(!h.TryGetComponent<IKnockbackable>(out var k)) continue;
            Vector2Int delta=player.board.WorldToCell(h.transform.position)-cell;
            Vector2Int dir=Mathf.Abs(delta.x)>=Mathf.Abs(delta.y)
                ? new Vector2Int((int)Mathf.Sign(delta.x),0)
                : new Vector2Int(0,(int)Mathf.Sign(delta.y));
            if(dir==Vector2Int.zero) dir=Vector2Int.right;
            k.Knockback(dir,knockback);
        }
    }
}
