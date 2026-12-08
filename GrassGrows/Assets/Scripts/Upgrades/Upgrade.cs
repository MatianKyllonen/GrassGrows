
using System.Collections.Generic;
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

    [Header("Upgrade Requirements")]
    [Tooltip("Upgrades that must be collected before this upgrade can appear.")]
    public List<Upgrade> requiredUpgrades = new List<Upgrade>();

    [Tooltip("If enabled, only one upgrade in the requirements list needs to be collected. Otherwise, all are required.")]
    public bool RequireAny = false;

    public virtual bool IsAvailable(PlayerController player)
    {
        if (requiredUpgrades == null || requiredUpgrades.Count == 0)
            return true;

        PlayerProgression progression = PlayerProgression.Instance;

        if (!progression)
            return false;

        if (RequireAny)
        {
            foreach (Upgrade required in requiredUpgrades)
            {
                if (required && progression.HasUpgrade(required))
                    return true;
            }

            return false;
        }
        else
        {
            foreach (Upgrade required in requiredUpgrades)
            {
                if (!required || !progression.HasUpgrade(required))
                    return false;
            }

            return true;
        }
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
