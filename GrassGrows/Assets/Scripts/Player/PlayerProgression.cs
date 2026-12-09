
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Upgrade;

public class PlayerProgression : MonoBehaviour
{
    public static PlayerProgression Instance { get; private set; }

    [Header("XP")]
    public Slider xpSlider;
    public int baseXpToLevel = 30;
    public int xpGrowthPerLevel = 15;
    public float xpMultiplier = 1f;   // Scholar
    public UnityEvent<int> onLevelChanged;

    [Header("XP Slider Animation")]
    public float xpSliderMoveSpeed = 0.5f;
    public float xpSliderIncrement = 0.05f;

    [Header("XP Gain Flash")]
    public Image xpGainFlash;
    public float xpGainFlashDuration = 0.4f;

    [Header("XP Color Progression")]
    public Color xpColorStart = Color.green;
    public Color xpColorEnd = Color.red;
    public float xpColorLerpSpeed = 3f;
    public float xpColorIncrement = 0.25f;

    [Header("Upgrades")]
    public Upgrade[] upgradePool;
    public UpgradeSelectionUI selectionUI;
    public Animator cardUIAnimator;

    [Header("Rarity Weights")]
    public float commonWeight = 50f;
    public float rareWeight = 30f;
    public float epicWeight = 15f;
    public float legendaryWeight = 5f;

    [Header("Repeat Bias")]
    [Range(0f, 1f)]
    [Tooltip("Chance that a rolled rarity offers a card you already own (with stacks left). Once per rarity per level-up.")]
    public float repeatChance = 0.5f;

    [Header("Testing")]
    [Tooltip("Upgrades listed here always show up in the card choices (unless maxed). With more than 3, a random 3 of them appear.")]
    public Upgrade[] testingUpgrades;

    public int Level { get; private set; } = 1;
    public int XP { get; private set; }
    public int XpToNext => baseXpToLevel + (Level - 1) * xpGrowthPerLevel;

    private PlayerController player;
    private readonly Dictionary<Upgrade, int> stacks = new Dictionary<Upgrade, int>();

    private int pendingLevelUps;
    private bool choosing;

    private Coroutine sliderCoroutine;
    private Coroutine flashCoroutine;

    private Image xpFillImage;
    private Color targetXPColor;

    public AudioClip levelUpSFX;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        player = GameManager.instance.player;

        if (xpSlider)
        {
            xpSlider.minValue = 0f;
            xpSlider.maxValue = 1f;
            xpSlider.value = 0f;

            if (xpSlider.fillRect)
                xpFillImage = xpSlider.fillRect.GetComponent<Image>();
        }

        if (xpGainFlash)
        {
            xpGainFlash.color = Color.white;
            xpGainFlash.enabled = false;
            xpGainFlash.raycastTarget = false;
        }

        Refresh();
        onLevelChanged?.Invoke(Level);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            AddXP(XpToNext / 2);
        }

        // Smoothly transition the XP bar's color.
        if (xpFillImage)
        {
            xpFillImage.color = Color.Lerp(
                xpFillImage.color,
                targetXPColor,
                1f - Mathf.Exp(-xpColorLerpSpeed * Time.unscaledDeltaTime)
            );
        }
    }

    public void AddXP(int amount)
    {
        if (player.IsDead) return;

        amount = Mathf.Max(1, Mathf.RoundToInt(amount * xpMultiplier));

        // Actually add the gained XP.
        XP += amount;

        bool leveledUp = false;

        while (XP >= XpToNext)
        {
            if (AudioManager.Instance && levelUpSFX)
                AudioManager.Instance.PlaySound(levelUpSFX, 0.20f);

            XP -= XpToNext;
            Level++;
            pendingLevelUps++;
            leveledUp = true;

            onLevelChanged?.Invoke(Level);
        }

        Refresh(true, leveledUp);

        if (pendingLevelUps > 0 && !choosing)
        {
            ShowChoices();
            cardUIAnimator.SetTrigger("Open");
        }
    }

    private void Refresh(bool showGainFlash = false, bool resetForLevel = false)
    {
        if (!xpSlider) return;

        float progress = (float)XP / XpToNext;

        float increment = Mathf.Max(0.001f, xpSliderIncrement);

        // Round down to the nearest XP threshold.
        float targetValue =
            Mathf.Floor(progress / increment) * increment;

        targetValue = Mathf.Clamp01(targetValue);

        // Reset the bar when entering a new level.
        if (resetForLevel)
        {
            if (sliderCoroutine != null)
                StopCoroutine(sliderCoroutine);

            xpSlider.value = 0f;
        }

        float previousValue = xpSlider.value;

        // Update the target color in 25% increments.
        float colorIncrement = Mathf.Max(0.001f, xpColorIncrement);

        float colorProgress =
            Mathf.Floor(progress / colorIncrement) * colorIncrement;

        colorProgress = Mathf.Clamp01(colorProgress);

        targetXPColor = Color.Lerp(
            xpColorStart,
            xpColorEnd,
            colorProgress
        );

        // Show the newly gained section in white.
        if (showGainFlash && targetValue > previousValue)
        {
            ShowGainFlash(previousValue, targetValue);
        }

        // Smoothly move the main slider.
        if (sliderCoroutine != null)
            StopCoroutine(sliderCoroutine);

        sliderCoroutine = StartCoroutine(
            AnimateXPSlider(targetValue)
        );
    }

    private IEnumerator AnimateXPSlider(float target)
    {
        while (!Mathf.Approximately(xpSlider.value, target))
        {
            xpSlider.value = Mathf.MoveTowards(
                xpSlider.value,
                target,
                xpSliderMoveSpeed * Time.unscaledDeltaTime
            );

            yield return null;
        }

        xpSlider.value = target;
        sliderCoroutine = null;
    }

    private void ShowGainFlash(float start, float end)
    {
        if (!xpGainFlash || !xpSlider.fillRect) return;

        // The flash image must be a sibling of the main Fill image
        // inside the slider's Fill Area.
        RectTransform flashRect = xpGainFlash.rectTransform;

        flashRect.anchorMin = new Vector2(start, 0f);
        flashRect.anchorMax = new Vector2(end, 1f);
        flashRect.offsetMin = Vector2.zero;
        flashRect.offsetMax = Vector2.zero;

        flashRect.SetAsLastSibling();

        xpGainFlash.color = Color.white;
        xpGainFlash.enabled = true;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FadeGainFlash());
    }

    private IEnumerator FadeGainFlash()
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, xpGainFlashDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            Color color = Color.white;
            color.a = 1f - Mathf.Clamp01(elapsed / duration);

            xpGainFlash.color = color;

            yield return null;
        }

        xpGainFlash.enabled = false;
        flashCoroutine = null;
    }

    private int Stacks(Upgrade u) =>
        stacks.TryGetValue(u, out var s) ? s : 0;

    private void ShowChoices()
    {
        var picks = new List<Upgrade>();

        // 1. Testing upgrades come first: up to 3, chosen at random if there are more
        var forced = new List<Upgrade>();
        foreach (var u in testingUpgrades)
            if (u && Stacks(u) < u.maxStacks && u.IsAvailable(player) && !forced.Contains(u))
                forced.Add(u);

        while (picks.Count < 3 && forced.Count > 0)
        {
            int i = Random.Range(0, forced.Count);
            picks.Add(forced[i]);
            forced.RemoveAt(i);
        }

        // 2. Fill the remaining slots from the normal pool
        var options = new List<Upgrade>();
        foreach (var u in upgradePool)
            if (u && Stacks(u) < u.maxStacks && u.IsAvailable(player) && !picks.Contains(u) && !options.Contains(u))
                options.Add(u);

        // Rarities whose repeat roll has already landed on this screen
        var repeatUsed = new HashSet<Rarity>();

        while (picks.Count < 3 && options.Count > 0)
        {
            var u = PickCard(options, repeatUsed);
            picks.Add(u);
            options.Remove(u);
        }

        // Shuffle so testing cards aren't always on the left
        for (int i = picks.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (picks[i], picks[j]) = (picks[j], picks[i]);
        }

        if (picks.Count == 0)
        {
            pendingLevelUps = 0;
            Time.timeScale = 1f;
            return;
        }

        choosing = true;
        Time.timeScale = 0f;
        selectionUI.Show(picks, Stacks, Choose);
    }

    private float WeightOf(Rarity r)
    {
        switch (r)
        {
            case Rarity.Rare:
                return rareWeight;

            case Rarity.Epic:
                return epicWeight;

            case Rarity.Legendary:
                return legendaryWeight;

            default:
                return commonWeight;
        }
    }

    // Rolls a rarity (only among rarities that still have cards), then picks a random card of it
    // Rolls a rarity, then picks a card of that rarity
    private Upgrade PickCard(List<Upgrade> options, HashSet<Rarity> repeatUsed)
    {
        Rarity rarity = RollRarity(options);
        var matches = options.FindAll(u => u.rarity == rarity);

        // Cards you already own that still have stacks left (options never contains maxed cards)
        if (!repeatUsed.Contains(rarity))
        {
            var owned = matches.FindAll(u => Stacks(u) > 0);

            if (owned.Count > 0 && Random.value < repeatChance)
            {
                repeatUsed.Add(rarity);   // landed: this rarity won't roll again on this screen
                return owned[Random.Range(0, owned.Count)];
            }
        }

        // Missed (or not eligible): any card of the rarity, which can still be one you own
        return matches[Random.Range(0, matches.Count)];
    }

    // Weighted roll among rarities that still have cards
    private Rarity RollRarity(List<Upgrade> options)
    {
        var available = new List<Rarity>();
        float total = 0f;

        foreach (Rarity r in System.Enum.GetValues(typeof(Rarity)))
        {
            if (!options.Exists(u => u.rarity == r)) continue;
            available.Add(r);
            total += WeightOf(r);
        }

        if (total <= 0f)
            return available[Random.Range(0, available.Count)];

        float roll = Random.Range(0f, total);
        foreach (var r in available)
        {
            roll -= WeightOf(r);
            if (roll <= 0f) return r;
        }

        return available[available.Count - 1];
    }

    public int CostFromFraction(float fraction) =>
        Mathf.CeilToInt(XpToNext * fraction);

    public bool TrySpendXP(int amount)
    {
        if (XP < amount) return false;

        XP -= amount;
        Refresh();

        return true;
    }

    public bool HasUpgrade(Upgrade upgrade)
    {
        return upgrade && Stacks(upgrade) > 0;
    }

    private void Choose(Upgrade u)
    {
        int stack = Stacks(u) + 1;
        stacks[u] = stack;
        u.Apply(player, stack);

        pendingLevelUps--;
        choosing = false;

        if (pendingLevelUps > 0)
        {
            ShowChoices();
        }
        else
        {
            StartCoroutine(CloseCards());
        }
    }

    private IEnumerator CloseCards()
    {
        cardUIAnimator.SetTrigger("Close");

        yield return new WaitForSecondsRealtime(0.5f);

        selectionUI.Hide();
        Time.timeScale = 1f;
    }
}
