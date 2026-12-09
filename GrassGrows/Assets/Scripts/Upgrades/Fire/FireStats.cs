using UnityEngine;

// One shared fire damage value for EVERY fire source (Fire Trail, Flame Slash, Footprints,
// Healing Flame...). It lives on the player, so it resets when the scene reloads.
public class FireStats : MonoBehaviour
{
    public static FireStats Instance { get; private set; }

    [Tooltip("Damage every fire tile deals per tick, before upgrades")]
    public int baseDamage = 3;

    [Tooltip("Added by Fire Damage upgrades")]
    public int bonusDamage = 0;

    public int Damage => Mathf.Max(1, baseDamage + bonusDamage);

    // Safe to call from anywhere, even before any fire upgrade has been taken
    public static int CurrentDamage => Instance ? Instance.Damage : 1;

    private void Awake() => Instance = this;

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static FireStats GetOrAdd(PlayerController p)
    {
        if (!p.TryGetComponent(out FireStats stats))
            stats = p.gameObject.AddComponent<FireStats>();
        return stats;
    }
}
