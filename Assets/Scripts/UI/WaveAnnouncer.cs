using TMPro;
using UnityEngine;

// NUEVO: texto grande en el centro ("WAVE 3") que aparece y se desvanece
public class WaveAnnouncer : IUpdatable
{
    private const float Duration = 2f;    // cuánto dura en pantalla
    private const float FadeTime = 0.5f;  // los últimos 0.5 s se va desvaneciendo

    private TextMeshProUGUI text;
    private float timer;

    public WaveAnnouncer(Transform canvas)
    {
        // Creamos el texto por código, como hijo del Canvas (así no suma campos al UIManager)
        GameObject obj = new GameObject("WaveAnnouncement", typeof(RectTransform));
        obj.transform.SetParent(canvas, false);
        obj.transform.SetAsFirstSibling(); // se dibuja detrás del HUD y del panel de pausa

        RectTransform rect = (RectTransform)obj.transform;
        rect.anchorMin = new Vector2(0.5f, 0.65f);   // centrado, un poco arriba del medio
        rect.anchorMax = new Vector2(0.5f, 0.65f);
        rect.sizeDelta = new Vector2(1400f, 200f);
        rect.anchoredPosition = Vector2.zero;

        text = obj.AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 110;
        text.fontStyle = FontStyles.Bold;
        text.raycastTarget = false; // importante: que no bloquee los clicks para colocar tropas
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

        // Opaco al principio; en los últimos FadeTime segundos se va apagando
        text.alpha = Mathf.Clamp01(timer / FadeTime);
    }
}