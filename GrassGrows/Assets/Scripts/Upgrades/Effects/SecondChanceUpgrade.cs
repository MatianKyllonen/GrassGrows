using UnityEngine;
[CreateAssetMenu(menuName="Upgrades/Second Chance")]
public class SecondChanceUpgrade : Upgrade
{
    public override void Apply(PlayerController p,int stack)
    {
        if(!p.GetComponent<SecondChanceEffect>()) p.gameObject.AddComponent<SecondChanceEffect>();
    }

    private void OnValidate()
    {
        rarity = Rarity.Legendary;
    }
}
