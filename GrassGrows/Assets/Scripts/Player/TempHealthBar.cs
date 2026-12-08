using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TempHealthBar : MonoBehaviour
{
    public Image pipPrefab;
    public Transform container;
    public Color color = new Color(0.4f, 0.8f, 1f);
    public float blinkBelow = 2f;
    public float blinkSpeed = 12f;

    private readonly List<Image> pips = new List<Image>();
    private TemporaryHealth temp;
    private int shown = -1;

    private void Update()
    {
        if (!temp)
        {
            var p = GameManager.instance ? GameManager.instance.player : null;
            if (p) p.TryGetComponent(out temp);
            if (!temp) return;
        }

        if (temp.Points != shown) Rebuild();

        if (pips.Count > 0 && shown > 0)
        {
            Color c = color;
            if (temp.SoonestRemaining < blinkBelow)
                c.a = Mathf.Lerp(0.25f, 1f, Mathf.PingPong(Time.unscaledTime * blinkSpeed, 1f));
            pips[0].color = c;
        }
    }

    private void Rebuild()
    {
        shown = temp.Points;

        while (pips.Count < shown)
            pips.Add(Instantiate(pipPrefab, container));

        for (int i = 0; i < pips.Count; i++)
        {
            bool on = i < shown;
            pips[i].gameObject.SetActive(on);
            if (on)
            {
                pips[i].color = color;
                pips[i].transform.SetAsLastSibling();   // always after the normal hearts
            }
        }
    }
}