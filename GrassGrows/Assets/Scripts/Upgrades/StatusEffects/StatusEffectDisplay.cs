using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

public class StatusEffectDisplay : MonoBehaviour
{
    private class Entry
    {
        public StatusIconType type;
        public Transform root;
        public SpriteRenderer icon, barBack, bar;
        public TextMeshPro countText;
        public Color baseColor;
        public Color barColor;
        public float fill = 1f;
        public float remaining = -1f;
        public int count;
        public float age;
        public float pulse;
    }

    private const float BarHeight = 0.05f;
    private const int WorldUILayer = 6;

    // Every icon type gets its own block of sorting orders (icon, bar back, bar, count text),
    // so two icons can never share a draw order.
    private const int OrdersPerIcon = 4;

    private static Sprite whiteSprite;
    private static Material unlitMaterial;

    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    private static readonly HashSet<StatusIconType> warnedMissing =
        new HashSet<StatusIconType>();

    private readonly Dictionary<StatusIconType, Entry> entries =
        new Dictionary<StatusIconType, Entry>();

    [Header("Debug (read only, updates live)")]
    [TextArea(2, 6)]
    [SerializeField] private string iconsDebug;

    private StatusIconLibrary lib;
    private SpriteRenderer enemySprite;
    private Transform container;
    private bool layoutDirty;
    private bool shown = true;

    public static StatusEffectDisplay Of(Enemy e)
    {
        if (!e.TryGetComponent(out StatusEffectDisplay d))
            d = e.gameObject.AddComponent<StatusEffectDisplay>();

        return d;
    }

    private void Awake()
    {
        lib = StatusIconLibrary.Instance;
        enemySprite = GetComponentInChildren<SpriteRenderer>();

        container = new GameObject("StatusIcons").transform;
        container.SetParent(transform, false);

        SetLayerRecursively(container.gameObject, WorldUILayer);
    }

    // ---------- API ----------

    public void SetIcon(
        StatusIconType type,
        float fill = 1f,
        float remaining = -1f,
        int count = 0)
    {
        if (!entries.TryGetValue(type, out var e))
        {
            e = CreateEntry(type);
            SetLayerRecursively(e.root.gameObject, WorldUILayer);
            entries[type] = e;

            // Position every icon straight away, not on the next LateUpdate
            Layout();
        }

        e.fill = Mathf.Clamp01(fill);
        e.remaining = remaining;
        e.count = count;

        if (e.countText)
        {
            e.countText.text = count > 0 ? count.ToString() : "";
            e.countText.gameObject.SetActive(count > 0);
        }
    }

    public void RemoveIcon(StatusIconType type)
    {
        if (!entries.TryGetValue(type, out var e))
            return;

        Destroy(e.root.gameObject);
        entries.Remove(type);

        Layout();
    }

    public bool HasIcon(StatusIconType type) =>
        entries.ContainsKey(type);

    public void Pulse(StatusIconType type)
    {
        if (entries.TryGetValue(type, out var e))
            e.pulse = 1f;
    }

    // ---------- Building ----------

    private static Sprite White()
    {
        if (whiteSprite)
            return whiteSprite;

        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        tex.filterMode = FilterMode.Point;
        tex.hideFlags = HideFlags.HideAndDontSave;

        whiteSprite = Sprite.Create(
            tex,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );

        whiteSprite.hideFlags = HideFlags.HideAndDontSave;

        return whiteSprite;
    }

    private SpriteRenderer MakeRenderer(
        string name,
        Transform parent,
        Sprite sprite,
        int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerID = SortingLayer.NameToID(lib.sortingLayerName);
        sr.sortingOrder = sortingOrder;

        // Use the assigned material, or automatically create Sprite Unlit Default.
        sr.sharedMaterial = lib.material
            ? lib.material
            : GetUnlitMaterial();

        // Bind this renderer's OWN texture explicitly. Icons share one runtime material,
        // so this guarantees each icon draws its own sprite and never another icon's art.
        if (sprite && sprite.texture)
        {
            var block = new MaterialPropertyBlock();
            sr.GetPropertyBlock(block);
            block.SetTexture(MainTexId, sprite.texture);
            sr.SetPropertyBlock(block);
        }

        return sr;
    }

    private Entry CreateEntry(StatusIconType type)
    {
        var e = new Entry();
        e.type = type;

        int baseOrder = lib.sortingOrder + (int)type * OrdersPerIcon;

        var rootGo = new GameObject("Status_" + type);
        e.root = rootGo.transform;
        e.root.SetParent(container, false);

        Sprite art = lib.GetSprite(type);
        Color tint = lib.GetColor(type);

        WarnIfSpriteIsShared(type, art);

        // Frozen has its own library slot. If only 'frost' is filled in, reuse it
        // instead of showing a pale square that looks blank.
        if (!art && type == StatusIconType.Frozen)
            art = lib.GetSprite(StatusIconType.Frost);

        if (!art && warnedMissing.Add(type))
        {
            Debug.LogWarning(
                "StatusIconLibrary: no sprite assigned for '" + type +
                "', showing a coloured square instead. " +
                "Check the '" + type.ToString().ToLower() +
                "' slot on the library asset in your Resources folder.");
        }

        e.icon = MakeRenderer(
            "Icon", e.root, art ? art : White(), baseOrder
        );

        Vector2 size = e.icon.sprite.bounds.size;
        float largest = Mathf.Max(size.x, size.y, 0.0001f);

        e.icon.transform.localScale =
            Vector3.one * (lib.iconSize / largest);

        e.baseColor = art ? Color.white : new Color(tint.r, tint.g, tint.b, 1f);
        e.icon.color = e.baseColor;

        // ---------- TMP Stack Counter ----------

        var textObject = new GameObject("StackCount");
        textObject.transform.SetParent(e.root, false);
        textObject.transform.localPosition =
            new Vector3(0f, 0f, -0.05f);

        e.countText = textObject.AddComponent<TextMeshPro>();

        e.countText.text = "";
        e.countText.alignment = TextAlignmentOptions.Center;
        e.countText.fontStyle = FontStyles.Bold;
        e.countText.fontSize = lib.countFontSize;
        e.countText.color = lib.countColor;
        e.countText.font = lib.countFont
            ? lib.countFont
            : TMP_Settings.defaultFontAsset;

        e.countText.textWrappingMode = TextWrappingModes.NoWrap;
        e.countText.overflowMode = TextOverflowModes.Overflow;

        var textRenderer =
            e.countText.GetComponent<MeshRenderer>();

        if (textRenderer)
        {
            textRenderer.sortingLayerID =
                SortingLayer.NameToID(lib.sortingLayerName);

            textRenderer.sortingOrder = baseOrder + 3;
        }

        textObject.SetActive(false);

        // ---------- Duration Bar ----------

        float barY = -(lib.iconSize * 0.5f + BarHeight + 0.01f);

        e.barBack = MakeRenderer(
            "BarBack", e.root, White(), baseOrder + 1
        );

        e.barBack.color = new Color(0f, 0f, 0f, 0.6f);

        e.barBack.transform.localPosition =
            new Vector3(0f, barY, 0f);

        e.barBack.transform.localScale =
            new Vector3(lib.iconSize, BarHeight, 1f);

        e.barColor = tint;

        e.bar = MakeRenderer(
            "Bar", e.root, White(), baseOrder + 2
        );

        e.bar.color = e.barColor;

        e.barBack.enabled = false;
        e.bar.enabled = false;

        SetLayerRecursively(rootGo, WorldUILayer);

        return e;
    }

    // If two icon types are given the same sprite in the library, they will look identical.
    private void WarnIfSpriteIsShared(StatusIconType type, Sprite art)
    {
        if (!art)
            return;

        foreach (StatusIconType other in
                 System.Enum.GetValues(typeof(StatusIconType)))
        {
            if (other == type)
                continue;

            if (lib.GetSprite(other) == art)
            {
                Debug.LogWarning(
                    "StatusIconLibrary: " + type + " and " + other +
                    " use the same sprite (" + art.name + "). " +
                    "They will look identical. Check the library asset.");
            }
        }
    }

    // ---------- Per-frame ----------

    private void LateUpdate()
    {
        bool visible = !enemySprite || enemySprite.enabled;

        if (visible != shown)
        {
            shown = visible;
            container.gameObject.SetActive(visible);
        }

        if (!shown)
            return;

        Vector3 scale = transform.lossyScale;

        container.position = transform.position + lib.offset;
        container.rotation = Quaternion.identity;

        container.localScale = new Vector3(
            Mathf.Abs(scale.x) > 0.0001f ? 1f / scale.x : 1f,
            Mathf.Abs(scale.y) > 0.0001f ? 1f / scale.y : 1f,
            1f
        );

        if (layoutDirty)
            Layout();

        float barY = -(lib.iconSize * 0.5f + BarHeight + 0.01f);

        foreach (var e in entries.Values)
        {
            e.age += Time.deltaTime;

            e.pulse = Mathf.MoveTowards(
                e.pulse, 0f, Time.deltaTime * 5f
            );

            float pop = lib.popTime > 0f
                ? Mathf.Clamp01(e.age / lib.popTime)
                : 1f;

            e.root.localScale = Vector3.one *
                (Mathf.Lerp(0.4f, 1f, pop) *
                (1f + 0.35f * e.pulse));

            float alpha = 1f;

            if (e.remaining >= 0f &&
                e.remaining < lib.blinkBelow)
            {
                alpha = Mathf.Lerp(
                    0.25f,
                    1f,
                    Mathf.PingPong(Time.time * lib.blinkSpeed, 1f)
                );
            }

            Color c = e.baseColor;
            c.a = alpha;
            e.icon.color = c;

            bool showBar = e.fill < 0.999f;

            e.barBack.enabled = showBar;
            e.bar.enabled = showBar;

            if (showBar)
            {
                float width = lib.iconSize * e.fill;

                e.bar.transform.localScale =
                    new Vector3(width, BarHeight, 1f);

                e.bar.transform.localPosition =
                    new Vector3(
                        -lib.iconSize * 0.5f + width * 0.5f,
                        barY,
                        0f
                    );

                Color bc = e.barColor;
                bc.a = alpha;
                e.bar.color = bc;
            }
        }
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private static Material GetUnlitMaterial()
    {
        if (unlitMaterial)
            return unlitMaterial;

        Shader shader = Shader.Find("Sprites/Default");

        if (!shader)
        {
            shader = Shader.Find(
                "Universal Render Pipeline/2D/Sprite-Unlit-Default"
            );
        }

        if (!shader)
            return null;

        unlitMaterial = new Material(shader);
        unlitMaterial.hideFlags = HideFlags.HideAndDontSave;

        return unlitMaterial;
    }

    // ---------- Layout ----------

    private void Layout()
    {
        layoutDirty = false;

        float step = lib.iconSize + lib.spacing;
        int count = entries.Count;
        int i = 0;

        var sb = new StringBuilder();

        foreach (StatusIconType t in
                 System.Enum.GetValues(typeof(StatusIconType)))
        {
            if (!entries.TryGetValue(t, out var e))
                continue;

            float x = (i - (count - 1) * 0.5f) * step;

            e.root.localPosition = new Vector3(x, 0f, 0f);

            // Readout for the Inspector: which icon, which sprite, where
            sb.Append(t)
              .Append("  sprite=")
              .Append(e.icon.sprite == whiteSprite
                  ? "FALLBACK SQUARE (no sprite in library)"
                  : e.icon.sprite ? e.icon.sprite.name : "none")
              .Append("  x=")
              .Append(x.ToString("0.00"))
              .Append('\n');

            i++;
        }

        iconsDebug = sb.ToString();
    }
}