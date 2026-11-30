using UnityEngine;
public class PhaseShiftEffect : MonoBehaviour
{
    PlayerController player; float stunDuration;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onDashCellPassed += OnCell;}
    void OnDisable(){if(player) player.onDashCellPassed -= OnCell;}
    public void Configure(float duration){stunDuration=duration;}
    void OnCell(Vector2Int cell)
    {
        foreach(var h in Physics2D.OverlapBoxAll(player.board.CellToWorld(cell),Vector2.one*player.board.cellSize*.8f,0f,player.enemyMask))
            if(h.TryGetComponent<Enemy>(out var e)) e.ApplyStun(stunDuration);
    }
}
