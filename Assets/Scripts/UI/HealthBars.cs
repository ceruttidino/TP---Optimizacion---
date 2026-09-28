using UnityEngine;

// Pool de barras de vida, cada barra es un solo sprite que se achica según la vida.
public class HealthBars
{
    private const float BarWidth = 0.8f;
    private const float BarHeight = 0.1f;
    private const float OffsetY = 0.6f;   // qué tan arriba de la unidad aparece

    private Pool pool;

    public HealthBars(GameObject barPrefab, Transform parent)
    {
        pool = new Pool(barPrefab, parent);
    }

    public SpriteRenderer Get()
    {
        SpriteRenderer bar = pool.Get(Vector2.zero).GetComponent<SpriteRenderer>();
        bar.enabled = false; // arranca oculta: la unidad tiene la vida llena
        return bar;
    }

    public void Release(SpriteRenderer bar)
    {
        pool.Release(bar.gameObject);
    }

    public void UpdateBar(SpriteRenderer bar, Vector2 unitPosition, float percent)
    {
        // Con la vida llena no se muestra
        bool visible = percent > 0f && percent < 1f;
        bar.enabled = visible;
        if (!visible)
            return;

        float width = BarWidth * percent;
        Transform barTransform = bar.transform;

        // Se achica desde la derecha
        barTransform.localScale = new Vector3(width, BarHeight, 1f);
        barTransform.position = new Vector3(unitPosition.x - (BarWidth - width) * 0.5f, unitPosition.y + OffsetY, 0f);

        // Verde con la vida llena, rojo cuando está por morir
        bar.color = Color.Lerp(Color.red, Color.green, percent);
    }
}
