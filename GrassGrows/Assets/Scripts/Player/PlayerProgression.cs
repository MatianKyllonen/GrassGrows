
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerProgression : MonoBehaviour
{
    public static PlayerProgression Instance { get; private set; }

    [Header("XP")]
    public Slider xpSlider;
    public int baseXpToLevel = 30;
    public int xpGrowthPerLevel = 15;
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
            AddXP(XpToNext);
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

        XP += amount;

        bool leveledUp = false;

        while (XP >= XpToNext)
        {
            AudioManager.Instance.PlaySound(levelUpSFX, 1f);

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
        var options = new List<Upgrade>();

        foreach (var u in upgradePool)
            if (u && Stacks(u) < u.maxStacks)
                options.Add(u);

        var picks = new List<Upgrade>();

        while (picks.Count < 3 && options.Count > 0)
        {
            int i = Random.Range(0, options.Count);
            picks.Add(options[i]);
            options.RemoveAt(i);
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

    public int CostFromFraction(float fraction) =>
        Mathf.CeilToInt(XpToNext * fraction);

    public bool TrySpendXP(int amount)
    {
        if (XP < amount) return false;

        XP -= amount;
        Refresh();

        return true;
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
