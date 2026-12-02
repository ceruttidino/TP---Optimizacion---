using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageNumberSystem : IUpdatable
{
    private const float Lifetime = 0.6f;          
    private const float RiseSpeed = 1.5f;         
    private const int MaxActive = 150;            
    private const float BigHitThreshold = 10f;   

    private static readonly Color NormalColor = Color.white;
    private static readonly Color BigHitColor = new Color32(0xF2, 0xC1, 0x4E, 0xFF);

    private class FloatingNumber
    {
        public TextMeshPro Text;
        public float TimeLeft;
        public float BaseScale;
    }

    private Transform parent;
    private List<FloatingNumber> active = new List<FloatingNumber>();
    private Stack<FloatingNumber> free = new Stack<FloatingNumber>();

    public DamageNumberSystem(Transform parent)
    {
        this.parent = parent;
    }

    public void Show(Vector2 position, float damage)
    {
        if (active.Count >= MaxActive)
            return; 

        FloatingNumber number = free.Count > 0 ? free.Pop() : Create();
        bool bigHit = damage >= BigHitThreshold;

        number.Text.text = Mathf.RoundToInt(damage).ToString();

        number.Text.color = bigHit ? BigHitColor : NormalColor;
        number.BaseScale = bigHit ? 1.4f : 1f;
        number.TimeLeft = Lifetime;

        Vector2 offset = new Vector2(Random.Range(-0.25f, 0.25f), 0.3f);
        number.Text.transform.position = position + offset;
        number.Text.gameObject.SetActive(true);

        active.Add(number);
    }

    public void Tick(float deltaTime)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            FloatingNumber number = active[i];
            number.TimeLeft -= deltaTime;

            if (number.TimeLeft <= 0f)
            {
                number.Text.gameObject.SetActive(false);
                free.Push(number);
                active.RemoveAt(i);
                continue;
            }

            float progress = 1f - number.TimeLeft / Lifetime;

            number.Text.transform.position += Vector3.up * (RiseSpeed * deltaTime);

            float pop = progress < 0.15f ? Mathf.Lerp(1.5f, 1f, progress / 0.15f) : 1f;
            float scale = number.BaseScale * pop;
            number.Text.transform.localScale = new Vector3(scale, scale, 1f);

            Color color = number.Text.color;
            color.a = progress < 0.5f ? 1f : 1f - (progress - 0.5f) / 0.5f;
            number.Text.color = color;
        }
    }

    private FloatingNumber Create()
    {
        GameObject obj = new GameObject("DamageNumber");
        obj.transform.SetParent(parent, false);

        TextMeshPro text = obj.AddComponent<TextMeshPro>();
        text.fontSize = 4f;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.sortingOrder = 20;                      
        text.rectTransform.sizeDelta = new Vector2(3f, 1f);

        obj.SetActive(false);

        FloatingNumber number = new FloatingNumber();
        number.Text = text;
        return number;
    }
}