using UnityEngine;

// One class for every "improve a status" card. Make one asset per card.
[CreateAssetMenu(menuName = "Upgrades/Status Stat Upgrade")]
public class StatusStatUpgrade : Upgrade
{
    public StatusStat stat;

    [Tooltip("Flat for damage and radius, seconds for durations, a fraction for FrostBuildup (0.25 = +25%)")]
    public float amount = 1f;

    [Tooltip("Builds the card text from stat and amount")]
    public bool autoDescription = true;

    [Tooltip("Only offer this card once you own a source of that status. Turn off for testing.")]
    public bool onlyWithSource = true;

    public override bool IsAvailable(PlayerController p)
    {
        if (!base.IsAvailable(p)) return false;
        if (!onlyWithSource) return true;
        if (!p.TryGetComponent<StatusStats>(out var s)) return false;

        switch (stat)
        {
            case StatusStat.BleedDamage:
            case StatusStat.BleedDuration:
                return s.hasBleed;

            case StatusStat.PoisonDamage:
            case StatusStat.PoisonDuration:
                return s.hasPoison;

            default:
                return s.hasFrost;
        }
    }

    public override void Apply(PlayerController p, int stack)
    {
        StatusStats.GetOrAdd(p).AddBonus(stat, amount);
    }

    public override string GetDescription()
    {
        if (!autoDescription) return description;

        string sign = amount >= 0f ? "+" : "-";
        float abs = Mathf.Abs(amount);

        string value;
        if (stat == StatusStat.FrostBuildup) value = Mathf.RoundToInt(abs * 100f) + "%";
        else if (IsDuration(stat)) value = abs.ToString("0.##") + "s";
        else value = abs.ToString("0.##");

        string text = $"{sign}{value} {Label(stat)}";
        return string.IsNullOrEmpty(description) ? text : text + "\n" + description;
    }

    private static bool IsDuration(StatusStat s) =>
        s == StatusStat.BleedDuration || s == StatusStat.PoisonDuration || s == StatusStat.FreezeDuration;

    public static string Label(StatusStat s)
    {
        switch (s)
        {
            case StatusStat.BleedDamage:    return "Bleed Damage";
            case StatusStat.BleedDuration:  return "Bleed Duration";
            case StatusStat.PoisonDamage:   return "Poison Damage";
            case StatusStat.PoisonDuration: return "Poison Duration";
            case StatusStat.FreezeDuration: return "Freeze Duration";
            case StatusStat.FrostBuildup:   return "Frost Buildup";
            case StatusStat.ShatterDamage:  return "Shatter Damage";
            case StatusStat.ShatterRadius:  return "Shatter Radius";
            default: return s.ToString();
        }
    }

    private void Reset()
    {
        title = "Status Upgrade";
        rarity = Rarity.Common;
        maxStacks = 5;
    }
}
