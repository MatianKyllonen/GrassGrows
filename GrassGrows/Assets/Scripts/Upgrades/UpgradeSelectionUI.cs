using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Upgrade;

public class UpgradeSelectionUI : MonoBehaviour
{
    [Serializable]
    public class Card
    {
        public Button button;
        public TMP_Text title;
        public TMP_Text description;
        public Image icon;
        public TMP_Text stacks;
        public TMP_Text rarity;
        public Image frame;
    }

    public GameObject panel;
    public Card[] cards;   // 3 cards
    [Tooltip("On: shows the level you'd reach by picking (a new card reads 1/3). Off: shows how many you own now (0/3).")]
    public bool showNextStack = true;

    [Header("Rarity Colors")]
    public Color commonColor = Color.white;
    public Color rareColor = new Color(0.3f, 0.6f, 1f);
    public Color epicColor = new Color(0.3f, 0.6f, 1f);
    public Color legendaryColor = new Color(1f, 0.75f, 0.2f);

    private List<Upgrade> current = new List<Upgrade>();
    private Action<Upgrade> onPick;

    private void Awake() => panel.SetActive(false);

    public void Show(List<Upgrade> options, Func<Upgrade, int> getStacks, Action<Upgrade> pick)
    {
        current = options;
        onPick = pick;
        panel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            bool has = i < options.Count;
            cards[i].button.gameObject.SetActive(has);
            if (!has) continue;

            var u = options[i];
            cards[i].title.text = u.title;
            cards[i].description.text = u.GetDescription();

            if (cards[i].stacks)
            {
                int shown = getStacks(u) + (showNextStack ? 1 : 0);
                cards[i].stacks.text = $"{shown}/{u.maxStacks}";
            }


            Color rc = u.rarity == Rarity.Legendary ? legendaryColor : u.rarity == Rarity.Epic ? epicColor : u.rarity == Rarity.Rare ? rareColor : commonColor;

            if (cards[i].rarity) { cards[i].rarity.text = u.rarity.ToString(); cards[i].rarity.color = rc; }
            if (cards[i].frame) cards[i].frame.color = rc;
            if (cards[i].icon) { cards[i].icon.sprite = u.icon; cards[i].icon.enabled = u.icon != null; }

            int index = i;
            cards[i].button.onClick.RemoveAllListeners();
            cards[i].button.onClick.AddListener(() => Pick(index));
        }

        if (EventSystem.current)   // so gamepad / keyboard navigation works
            EventSystem.current.SetSelectedGameObject(cards[0].button.gameObject);
    }

    public void Hide() => panel.SetActive(false);

    private void Update()
    {
        if (!panel.activeSelf) return;
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.digit1Key.wasPressedThisFrame) Pick(0);
        else if (kb.digit2Key.wasPressedThisFrame) Pick(1);
        else if (kb.digit3Key.wasPressedThisFrame) Pick(2);
    }

    private void Pick(int i)
    {
        if (i < current.Count) onPick?.Invoke(current[i]);
    }
}