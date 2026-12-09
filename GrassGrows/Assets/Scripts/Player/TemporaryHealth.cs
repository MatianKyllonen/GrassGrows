using System;
using System.Collections.Generic;
using UnityEngine;

public class TemporaryHealth : MonoBehaviour
{
    [Tooltip("Seconds each point lasts")]
    public float baseDuration = 15f;
    [Tooltip("Added by upgrades")]
    public float durationBonus = 0f;
    public int maxPoints = 9;

    public event Action<int> onChanged;

    private readonly List<float> expiry = new List<float>();

    public int Points => expiry.Count;
    public float Duration => Mathf.Max(1f, baseDuration + durationBonus);
    public float SoonestRemaining => expiry.Count > 0 ? Mathf.Max(0f, expiry[0] - Time.time) : 0f;

    public static TemporaryHealth GetOrAdd(PlayerController p)
    {
        if (!p.TryGetComponent(out TemporaryHealth t))
            t = p.gameObject.AddComponent<TemporaryHealth>();
        return t;
    }

    public void Add(int amount)
    {
        if (amount <= 0) return;

        for (int i = 0; i < amount; i++)
        {
            if (expiry.Count >= maxPoints) expiry[0] = Time.time + Duration;   // full: refresh the oldest
            else expiry.Add(Time.time + Duration);
            expiry.Sort();
        }
        onChanged?.Invoke(Points);
    }

    // Takes one point. Returns false if there is none.
    public bool Absorb()
    {
        if (expiry.Count == 0) return false;
        expiry.RemoveAt(0);
        onChanged?.Invoke(Points);
        return true;
    }

    private void Update()
    {
        bool changed = false;
        while (expiry.Count > 0 && expiry[0] <= Time.time)
        {
            expiry.RemoveAt(0);
            changed = true;
        }
        if (changed) onChanged?.Invoke(Points);
    }
}