using System.Collections.Generic;
using UnityEngine;

public class BloodSystem
{
    private const int MaxSplats = 400;          
    private const int DropletsPerSplat = 3;     
    private const int SortingOrder = -5;        

    private static readonly Color BloodColor = new Color32(0x5A, 0x0A, 0x0A, 0xD9);

    private Sprite sprite;
    private Transform parent;

    private Queue<SpriteRenderer> active = new Queue<SpriteRenderer>();
    private Stack<SpriteRenderer> free = new Stack<SpriteRenderer>();

    public BloodSystem(Sprite sprite, Transform parent)
    {
        this.sprite = sprite;
        this.parent = parent;
    }

    public void Splat(Vector2 position, float size)
    {
        Place(position, size * Random.Range(0.9f, 1.3f));

        for (int i = 0; i < DropletsPerSplat; i++)
        {
            Vector2 offset = Random.insideUnitCircle * size * 0.9f;
            Place(position + offset, size * Random.Range(0.15f, 0.35f));
        }
    }

    public void Clear()
    {
        while (active.Count > 0)
        {
            SpriteRenderer splat = active.Dequeue();
            splat.enabled = false;
            free.Push(splat);
        }
    }

    private void Place(Vector2 position, float size)
    {
        SpriteRenderer splat = GetSplat();
        Transform splatTransform = splat.transform;

        splatTransform.position = position;
        splatTransform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        splatTransform.localScale = new Vector3(size, size * Random.Range(0.6f, 1f), 1f);

        float shade = Random.Range(0.75f, 1.1f);
        splat.color = new Color(BloodColor.r * shade, BloodColor.g * shade, BloodColor.b * shade, BloodColor.a);

        splat.enabled = true;
        active.Enqueue(splat);
    }

    private SpriteRenderer GetSplat()
    {
        if (active.Count >= MaxSplats)
            return active.Dequeue();

        if (free.Count > 0)
            return free.Pop();

        return Create();
    }

    private SpriteRenderer Create()
    {
        GameObject obj = new GameObject("BloodSplat");
        obj.transform.SetParent(parent, false);

        SpriteRenderer splat = obj.AddComponent<SpriteRenderer>();
        splat.sprite = sprite;
        splat.sortingOrder = SortingOrder;
        return splat;
    }
}