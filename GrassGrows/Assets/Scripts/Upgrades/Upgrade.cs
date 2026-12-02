
using UnityEngine;

public abstract class Upgrade : ScriptableObject
{
    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    public string title = "Upgrade";

    [TextArea]
    public string description;

    public Sprite icon;

    [Tooltip("How many times this card can be picked")]
    public int maxStacks = 5;

    public Rarity rarity = Rarity.Common;

    public virtual string GetDescription() => description;

    // Stack = how many times it has been picked, including this one.
    public abstract void Apply(PlayerController player, int stack);
}
