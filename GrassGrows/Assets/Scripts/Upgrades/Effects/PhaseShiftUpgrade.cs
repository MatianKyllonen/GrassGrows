using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Phase Shift")]
public class PhaseShiftUpgrade : Upgrade
{
    public float baseStunDuration=.5f,stunPerStack=.15f;
    public override void Apply(PlayerController p,int stack)
    {
        var fx=p.GetComponent<PhaseShiftEffect>() ?? p.gameObject.AddComponent<PhaseShiftEffect>();
        fx.Configure(baseStunDuration+(stack-1)*stunPerStack);
    }

    private void OnValidate()
    {
        title = "Phase Shift";
        description = "Enemies you pass through during a dash are briefly stunned.";
        rarity = Rarity.Rare;
    }
}
