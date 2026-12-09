using System.Collections.Generic;
using UnityEngine;

public static class DamageModifiers
{
    private static readonly Dictionary<object, float> mods = new Dictionary<object, float>();

    public static void Set(object key, float multiplier)
    {
        if (Mathf.Approximately(multiplier, 1f)) mods.Remove(key);
        else mods[key] = multiplier;
    }

    public static void Remove(object key) => mods.Remove(key);

    public static int Apply(int damage)
    {
        float m = 1f;
        foreach (var v in mods.Values) m *= v;
        return Mathf.Max(1, Mathf.CeilToInt(damage * m - 0.001f));
    }
}