using UnityEngine;
public class PhaseShiftEffect : MonoBehaviour
{
    PlayerController player; float stunDuration; AudioClip stunPulseSFX;
    void Awake(){player=GetComponent<PlayerController>();}
    void OnEnable(){if(player) player.onDashCellPassed += OnCell;}
    void OnDisable(){if(player) player.onDashCellPassed -= OnCell;}
    public void Configure(float duration, AudioClip sfx){stunDuration=duration;stunPulseSFX=sfx;}
    void OnCell(Vector2Int cell)
    {
        bool stunnedAny = false;
        foreach(var h in Physics2D.OverlapBoxAll(player.board.CellToWorld(cell),Vector2.one*player.board.cellSize*.8f,0f,player.enemyMask))
            if(h.TryGetComponent<Enemy>(out var e) && e && !e.IsDead) { e.ApplyStun(stunDuration); stunnedAny = true; }
        if(stunnedAny && AudioManager.Instance) AudioManager.Instance.PlaySound(stunPulseSFX, 0.45f, 0.15f);
    }
}
