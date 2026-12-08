using UnityEngine;
public class ThunderDashEffect : MonoBehaviour
{
    PlayerController player; int damage; float debuffDuration; GameObject lightningVisual; AudioClip lightningSFX;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onDashCellPassed += OnCell;}
    void OnDisable(){if(player) player.onDashCellPassed -= OnCell;}
    public void Configure(int damage,float duration,GameObject visual, AudioClip lightning) {this.damage=damage;debuffDuration=duration;lightningVisual=visual; lightningSFX = lightning; }
    void OnCell(Vector2Int cell)
    {
        var hits=Physics2D.OverlapBoxAll(player.board.CellToWorld(cell),Vector2.one*player.board.cellSize*.8f,0f,player.enemyMask);
        foreach(var h in hits) if(h.TryGetComponent<Enemy>(out var e))
        { e.Hit(player.transform.position,damage); e.ApplySlow(.2f,debuffDuration); }
        if(lightningVisual){var fx=Instantiate(lightningVisual,player.board.CellToWorld(cell),Quaternion.identity);Destroy(fx,.5f);}
        AudioManager.Instance.PlaySound(lightningSFX, 0.2f);
    }
}
