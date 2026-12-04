using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public static BossHealthBar Instance { get; private set; }

    [Tooltip("A CHILD object holding the slider and label. It gets hidden, so it must not be the object this script is on.")]
    public GameObject panel;
    public Slider slider;
    public TMP_Text nameLabel;
    public string bossName = "The King";
    public float smoothSpeed = 3f;

    private Enemy boss;

    private void Awake()
    {
        Instance = this;
        if (panel) panel.SetActive(false);
    }

    public void Track(Enemy e)
    {
        boss = e;
        if (nameLabel) nameLabel.text = bossName;
        if (slider) { slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f; }
        if (panel) panel.SetActive(true);
    }

    private void Update()
    {
        if (!panel || !panel.activeSelf) return;

        if (!boss)   // dead or destroyed
        {
            panel.SetActive(false);
            return;
        }

        float target = (float)boss.health / boss.maxHealth;
        slider.value = Mathf.MoveTowards(slider.value, target, smoothSpeed * Time.unscaledDeltaTime);
    }
}