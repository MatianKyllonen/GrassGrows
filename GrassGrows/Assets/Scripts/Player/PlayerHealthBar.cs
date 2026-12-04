
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public Image[] pips;
    public Color fullColor = Color.white;
    public Color emptyColor = new Color(0.2f, 0.2f, 0.2f, 0.6f);

    [Header("Hit Effect")]
    [Tooltip("Material using the UI/FlashWhite shader. Leave empty for a plain color flash.")]
    public Material flashMaterial;
    public float flashDuration = 0.25f;
    public float shakeDuration = 0.3f;
    public float shakeStrength = 8f;

    private readonly List<Image> allPips = new List<Image>();
    private readonly Dictionary<Image, Coroutine> effects = new Dictionary<Image, Coroutine>();
    private readonly Dictionary<Image, Vector2> basePositions = new Dictionary<Image, Vector2>();

    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");

    private GridLayoutGroup gridLayout;
    private RectTransform container;

    private int lastHealth = -1;

    private void Awake()
    {
        container = transform as RectTransform;
        gridLayout = GetComponent<GridLayoutGroup>();

        foreach (Image pip in pips)
        {
            if (pip == null) continue;

            allPips.Add(pip);
            Prepare(pip);
        }
    }

    private void Start()
    {
        var player = GameManager.instance.player;

        player.onHealthChanged.AddListener(SetHealth);

        SetHealth(player.Health, player.maxHealth);
    }

    private void OnDestroy()
    {
        if (!flashMaterial) return;

        foreach (var pip in allPips)
        {
            if (pip && pip.material != flashMaterial)
                Destroy(pip.material);
        }
    }

    private void Prepare(Image pip)
    {
        if (flashMaterial)
        {
            pip.material = new Material(flashMaterial);
            pip.material.SetFloat(FlashAmountID, 0f);
        }
    }

    public void SetHealth(int current, int max)
    {
        // Create additional hearts when maximum health increases.
        while (allPips.Count < max)
        {
            if (allPips.Count == 0)
            {
                Debug.LogWarning("PlayerHealthBar needs at least one heart assigned.");
                return;
            }

            Image template = allPips[0];

            GameObject newHeart = Instantiate(
                template.gameObject,
                template.transform.parent,
                false
            );

            RectTransform newRect = newHeart.GetComponent<RectTransform>();

            // Let the GridLayoutGroup determine the position.
            newRect.anchoredPosition = Vector2.zero;
            newRect.localScale = Vector3.one;
            newRect.localRotation = Quaternion.identity;

            Image newPip = newHeart.GetComponent<Image>();

            Prepare(newPip);
            allPips.Add(newPip);
        }

        // Update the grid after adding new children.
        if (gridLayout)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(container);
        }

        int previous = lastHealth;
        lastHealth = current;

        // Update visibility and colors.
        for (int i = 0; i < allPips.Count; i++)
        {
            allPips[i].gameObject.SetActive(i < max);

            if (i < max && !effects.ContainsKey(allPips[i]))
                allPips[i].color = ColorFor(i);
        }

        // Rebuild again after changing visibility.
        if (gridLayout)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(container);
        }

        if (previous >= 0)
        {
            // Lost hearts shake and flash.
            if (current < previous)
            {
                for (int i = current; i < previous && i < max; i++)
                    PlayEffect(allPips[i], i, true);
            }
            // Restored hearts flash without shaking.
            else if (current > previous)
            {
                for (int i = previous; i < current && i < max; i++)
                    PlayEffect(allPips[i], i, false);
            }
        }
    }

    private Color ColorFor(int index) =>
        index < lastHealth ? fullColor : emptyColor;

    // ---------- Hit and healing effects ----------

    private void PlayEffect(Image pip, int index, bool shake)
    {
        if (effects.TryGetValue(pip, out Coroutine runningEffect))
        {
            StopCoroutine(runningEffect);

            if (basePositions.TryGetValue(pip, out Vector2 originalPosition))
                pip.rectTransform.anchoredPosition = originalPosition;
        }
        else
        {
            basePositions[pip] = pip.rectTransform.anchoredPosition;
        }

        effects[pip] = StartCoroutine(FlashEffect(pip, index, shake));
    }

    private IEnumerator FlashEffect(Image pip, int index, bool shake)
    {
        RectTransform rt = pip.rectTransform;
        Vector2 basePos = basePositions[pip];
        Material mat = flashMaterial ? pip.material : null;

        float duration = shake
            ? Mathf.Max(flashDuration, shakeDuration)
            : flashDuration;

        if (duration <= 0f)
        {
            if (mat) mat.SetFloat(FlashAmountID, 0f);

            pip.color = ColorFor(index);
            rt.anchoredPosition = basePos;

            effects.Remove(pip);
            yield break;
        }

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            if (shake && timer < shakeDuration)
            {
                float falloff = 1f - timer / shakeDuration;

                rt.anchoredPosition =
                    basePos + Random.insideUnitCircle * shakeStrength * falloff;
            }
            else
            {
                rt.anchoredPosition = basePos;
            }

            float flash = timer < flashDuration
                ? 1f - timer / flashDuration
                : 0f;

            if (mat)
                mat.SetFloat(FlashAmountID, flash);
            else
                pip.color = Color.Lerp(ColorFor(index), Color.white, flash);

            yield return null;
        }

        rt.anchoredPosition = basePos;

        if (mat)
            mat.SetFloat(FlashAmountID, 0f);

        pip.color = ColorFor(index);

        effects.Remove(pip);
    }
}
