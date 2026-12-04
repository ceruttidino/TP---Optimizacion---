using UnityEngine;

public class HealthBars
{
    private const float BarWidth = 0.8f;
    private const float BarHeight = 0.1f;
    private const float OffsetY = 0.6f;

    private Pool pool;

    public HealthBars(GameObject barPrefab, Transform parent)
    {
        pool = new Pool(barPrefab, parent);
    }

    public SpriteRenderer Get()
    {
        SpriteRenderer bar = pool.Get(Vector2.zero).GetComponent<SpriteRenderer>();
        bar.enabled = false;
        return bar;
    }

    public void Release(SpriteRenderer bar)
    {
        pool.Release(bar.gameObject);
    }

    public void UpdateBar(SpriteRenderer bar, Vector2 unitPosition, float percent)
    {
        bool visible = percent > 0f && percent < 1f;
        bar.enabled = visible;
        if (!visible)
            return;

        float width = BarWidth * percent;
        Transform barTransform = bar.transform;

        barTransform.localScale = new Vector3(width, BarHeight, 1f);
        barTransform.position = new Vector3(unitPosition.x - (BarWidth - width) * 0.5f, unitPosition.y + OffsetY, 0f);

        bar.color = Color.Lerp(Color.red, Color.green, percent);
    }
}
