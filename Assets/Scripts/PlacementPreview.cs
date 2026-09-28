using UnityEngine;

// el "fantasma" de la tropa que sigue al mouse + el círculo de su rango.
public class PlacementPreview
{
    private static readonly Color InvalidColor = new Color(1f, 0.2f, 0.2f, 0.5f);
    private static readonly Color RangeValidColor = new Color(1f, 1f, 1f, 0.15f);
    private static readonly Color RangeInvalidColor = new Color(1f, 0.2f, 0.2f, 0.15f);

    private SpriteRenderer ghost;
    private SpriteRenderer range;
    private TroopConfig currentTroop;
    private Color ghostValidColor;

    public PlacementPreview(Sprite rangeCircleSprite)
    {
        // Se crean una sola vez al arrancar y después solo se mueven / prenden / apagan
        ghost = CreateRenderer("PlacementGhost", 5);
        range = CreateRenderer("PlacementRange", 4);
        range.sprite = rangeCircleSprite;
        Hide();
    }

    public void Show(TroopConfig troop, Vector2 position, bool valid)
    {
        // Si cambió la tropa elegida, copiamos su aspecto
        if (troop != currentTroop)
            CopyLook(troop);

        ghost.transform.position = position;
        range.transform.position = position;

        ghost.color = valid ? ghostValidColor : InvalidColor;
        range.color = valid ? RangeValidColor : RangeInvalidColor;

        ghost.enabled = true;
        range.enabled = true;
    }

    public void Hide()
    {
        ghost.enabled = false;
        range.enabled = false;
    }

    private void CopyLook(TroopConfig troop)
    {
        currentTroop = troop;

        // Mismo sprite, color y tamaño que el prefab de la tropa, pero semitransparente
        SpriteRenderer source = troop.Prefab.GetComponentInChildren<SpriteRenderer>();
        if (source != null)
        {
            ghost.sprite = source.sprite;
            ghostValidColor = new Color(source.color.r, source.color.g, source.color.b, 0.5f);
        }
        ghost.transform.localScale = troop.Prefab.transform.localScale;

        // El círculo mide 1 unidad: lo escalamos al diámetro del rango de ataque
        float diameter = troop.AttackRange * 2f;
        range.transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    private static SpriteRenderer CreateRenderer(string name, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }
}
