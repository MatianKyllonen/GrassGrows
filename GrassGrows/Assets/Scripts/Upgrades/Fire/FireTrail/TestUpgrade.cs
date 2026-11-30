using UnityEngine;

[CreateAssetMenu(
    fileName = "New Test Upgrade",
    menuName = "Upgrades/Test Upgrade"
)]
public class TestUpgrade : Upgrade
{
    public override void Apply(PlayerController p, int stack)
    {
    }
}