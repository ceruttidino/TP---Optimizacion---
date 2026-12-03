using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Un solo tick mueve todas las luces de las fogatas. No se crean luces nuevas.
public class AmbienceSystem : IUpdatable
{
    private Light2D[] fires;
    private float[] baseIntensity;
    private float[] phase;
    private Light2D castle;
    private float castleBase;
    private float castleBoost;
    private Image flash;
    private float flashAlpha;
    private float time;

    public AmbienceSystem(Transform campfires, Transform nexus, Transform canvas)
    {
        fires = campfires != null ? campfires.GetComponentsInChildren<Light2D>(true) : new Light2D[0];
        baseIntensity = new float[fires.Length];
        phase = new float[fires.Length];

        for (int i = 0; i < fires.Length; i++)
        {
            baseIntensity[i] = fires[i].intensity;
            phase[i] = i * 1.37f;
        }

        if (nexus != null)
        {
            castle = nexus.GetComponentInChildren<Light2D>(true);
            if (castle != null)
                castleBase = castle.intensity;
        }

        CreateFlash(canvas);
    }

    public void Hit()
    {
        castleBoost = 1.1f;
        flashAlpha = 0.28f;
        if (flash != null)
            flash.enabled = true;
    }

    public void Tick(float deltaTime)
    {
        time += deltaTime;

        for (int i = 0; i < fires.Length; i++)
        {
            float wave = Mathf.Sin((time + phase[i]) * 9f);
            float flutter = Mathf.Sin((time + phase[i]) * 23f);
            float amount = 0.84f + 0.16f * (wave * 0.7f + flutter * 0.3f);
            fires[i].intensity = baseIntensity[i] * amount;
        }

        if (castle != null)
        {
            castleBoost = Mathf.MoveTowards(castleBoost, 0f, deltaTime * 3.5f);
            castle.intensity = castleBase + castleBoost;
        }

        if (flash == null)
            return;

        flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, deltaTime * 1.4f);
        Color color = flash.color;
        color.a = flashAlpha;
        flash.color = color;
        flash.enabled = flashAlpha > 0.01f;
    }

    private void CreateFlash(Transform canvas)
    {
        if (canvas == null)
            return;

        GameObject obj = new GameObject("DamageFlash", typeof(RectTransform));
        obj.transform.SetParent(canvas, false);
        obj.transform.SetAsFirstSibling();

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        flash = obj.AddComponent<Image>();
        flash.sprite = White();
        flash.raycastTarget = false;
        flash.color = new Color(0.55f, 0.02f, 0.02f, 0f);
        flash.enabled = false;
    }

    private static Sprite white;

    private static Sprite White()
    {
        if (white == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            white = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 1f);
        }

        return white;
    }
}
