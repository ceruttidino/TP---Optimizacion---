using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageNumberSystem : IUpdatable
{
    private const int MaxActive = 150;
    private const float Duration = 0.6f;
    private const float RiseSpeed = 1.5f;
    private const float BigHitThreshold = 10f;
    private const float NormalSize = 4f;
    private const float BigSize = 6f;
    private const float RandomOffset = 0.2f;
    private const int SortingOrder = 100;

    private static readonly Color NormalColor = new Color(0.93f, 0.93f, 0.93f);    
    private static readonly Color BigColor = new Color(0.95f, 0.76f, 0.31f);      

    private class DamageNumber
    {
        public TextMeshPro Text;
        public Color Color;
        public float Timer;
    }

    private Transform parent;
    private Stack<DamageNumber> free = new Stack<DamageNumber>();
    private List<DamageNumber> active = new List<DamageNumber>(MaxActive);

    public DamageNumberSystem(Transform parent)
    {
        this.parent = parent;

        for (int i = 0; i < MaxActive; i++)
            free.Push(Create());
    }

    public void Show(Vector2 position, float damage)
    {
        DamageNumber number;

        if (free.Count > 0)
        {
            number = free.Pop();
        }
        else
        {
            number = active[0];
            active.RemoveAt(0);
        }

        bool big = damage >= BigHitThreshold;

        number.Text.SetText("{0:0}", damage);           
        number.Text.fontSize = big ? BigSize : NormalSize;
        number.Color = big ? BigColor : NormalColor;
        number.Text.color = number.Color;
        number.Text.transform.position = position + Random.insideUnitCircle * RandomOffset;
        number.Timer = 0f;
        number.Text.gameObject.SetActive(true);

        active.Add(number);
    }

    public void Tick(float deltaTime)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            DamageNumber number = active[i];
            number.Timer += deltaTime;

            if (number.Timer >= Duration)
            {
                number.Text.gameObject.SetActive(false);
                active.RemoveAt(i);
                free.Push(number);
                continue;
            }

            number.Text.transform.position += Vector3.up * (RiseSpeed * deltaTime);

            float t = number.Timer / Duration;
            Color color = number.Color;
            color.a = 1f - t * t;                       
            number.Text.color = color;
        }
    }

    private DamageNumber Create()
    {
        GameObject obj = new GameObject("DamageNumber");
        obj.transform.SetParent(parent, false);

        TextMeshPro text = obj.AddComponent<TextMeshPro>();
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;   
        text.sortingOrder = SortingOrder;                   

        obj.SetActive(false);

        DamageNumber number = new DamageNumber();
        number.Text = text;
        return number;
    }
}