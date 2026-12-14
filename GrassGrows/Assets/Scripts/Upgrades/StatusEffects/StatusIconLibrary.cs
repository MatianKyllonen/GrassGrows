
using UnityEngine;
using TMPro;

// Left-to-right order of the icons above an enemy
public enum StatusIconType
{
    Checkmate,
    Bleed,
    Poison,
    Frost,
    Frozen
}

// Put ONE of these in a Resources folder, named exactly "StatusIconLibrary":
// Assets/Resources/StatusIconLibrary.asset
// Without it, icons still work and show as coloured squares.
[CreateAssetMenu(menuName = "Status/Status Icon Library")]
public class StatusIconLibrary : ScriptableObject
{
    [Header("Icons (leave empty to show a coloured square)")]
    public Sprite checkmate;
    public Sprite bleed;
    public Sprite poison;
    public Sprite frost;
    public Sprite frozen;

    [Header("Text")]
    public TMP_FontAsset countFont;
    public Color countColor = Color.white;
    public float countFontSize = 3.2f;

    [Header("Fallback square and frost bar colours")]
    public Color checkmateColor = new Color(1f, 0.85f, 0.2f);
    public Color bleedColor = new Color(0.85f, 0.1f, 0.15f);
    public Color poisonColor = new Color(0.4f, 0.85f, 0.2f);
    public Color frostColor = new Color(0.45f, 0.8f, 1f);
    public Color frozenColor = new Color(0.8f, 0.95f, 1f);

    [Header("Layout (world units, 1 = one board square)")]
    public Vector3 offset = new Vector3(0f, 0.8f, 0f);
    public float iconSize = 0.3f;
    public float spacing = 0.05f;

    [Header("Rendering")]
    public string sortingLayerName = "Default";
    public int sortingOrder = 100;

    [Tooltip("Use an UNLIT sprite material so the night lighting doesn't darken the icons. Empty = default.")]
    public Material material;

    [Header("Animation")]
    [Tooltip("Timed icons (bleed, poison, frozen) blink when this many seconds are left")]
    public float blinkBelow = 1f;
    public float blinkSpeed = 14f;
    public float popTime = 0.12f;

    public Sprite GetSprite(StatusIconType t)
    {
        switch (t)
        {
            case StatusIconType.Checkmate: return checkmate;
            case StatusIconType.Bleed: return bleed;
            case StatusIconType.Poison: return poison;
            case StatusIconType.Frost: return frost;
            default: return frozen;
        }
    }

    public Color GetColor(StatusIconType t)
    {
        switch (t)
        {
            case StatusIconType.Checkmate: return checkmateColor;
            case StatusIconType.Bleed: return bleedColor;
            case StatusIconType.Poison: return poisonColor;
            case StatusIconType.Frost: return frostColor;
            default: return frozenColor;
        }
    }

    // ---------- Loading ----------

    private static StatusIconLibrary cached;

    public static StatusIconLibrary Instance
    {
        get
        {
            if (cached)
                return cached;

            cached = Resources.Load<StatusIconLibrary>(
                "StatusIconLibrary"
            );

            if (!cached)
            {
                // No asset yet: use defaults (coloured squares).
                cached = CreateInstance<StatusIconLibrary>();
                cached.hideFlags = HideFlags.HideAndDontSave;

                Debug.Log(
                    "StatusIconLibrary: no asset found at Resources/StatusIconLibrary, using coloured squares."
                );
            }

            return cached;
        }
    }
}
