using TMPro;
using UnityEngine;

public class WaveAnnouncer : IUpdatable
{
    private const float Duration = 2f;
    private const float FadeTime = 0.5f;

    private TextMeshProUGUI text;
    private float timer;

    public WaveAnnouncer(Transform canvas)
    {
        GameObject obj = new GameObject("WaveAnnouncement", typeof(RectTransform));
        obj.transform.SetParent(canvas, false);
        obj.transform.SetAsFirstSibling();

        RectTransform rect = (RectTransform)obj.transform;
        rect.anchorMin = new Vector2(0.5f, 0.65f);
        rect.anchorMax = new Vector2(0.5f, 0.65f);
        rect.sizeDelta = new Vector2(1400f, 200f);
        rect.anchoredPosition = Vector2.zero;

        text = obj.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 110;
        text.fontStyle = FontStyles.Bold;
        text.raycastTarget = false;
        text.enabled = false;
    }

    public void Show(string message)
    {
        text.text = message;
        text.alpha = 1f;
        text.enabled = true;
        timer = Duration;
    }

    public void Tick(float deltaTime)
    {
        if (timer <= 0f)
            return;

        timer -= deltaTime;
        if (timer <= 0f)
        {
            text.enabled = false;
            return;
        }

        text.alpha = Mathf.Clamp01(timer / FadeTime);
    }
}
