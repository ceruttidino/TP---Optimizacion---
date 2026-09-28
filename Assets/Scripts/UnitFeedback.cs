using UnityEngine;
using UnityEngine.UIElements;

// El flash al recibir daño y la barra de vida de UNA unidad.
public class UnitFeedback
{
    private const float FlashDuration = 0.1f;

    private SpriteRenderer renderer;
    private SpriteRenderer bar;
    private Color baseColor;
    private float maxHealth;
    private float lastHealth;
    private float flashTimer;

    // Al aparecer la unidad
    public void Attach(GameObject view, HealthBars bars)
    {
        renderer = view.GetComponent<SpriteRenderer>();
        baseColor = renderer.color;
        bar = bars.Get();
        flashTimer = 0f;
    }

    public void SetMaxHealth(float maxHealth)
    {
        this.maxHealth = maxHealth;
        this.lastHealth = maxHealth;
    }

    // Todos los frames, desde el sistema dueño de la unidad
    public void Tick(float deltaTime, float health, Vector2 position, HealthBars bars)
    {
        // bajo la vida? flash blanco
        if (health < lastHealth)
        {
            flashTimer = FlashDuration;
            renderer.color = Color.white;
        }
        lastHealth = health;

        if (flashTimer > 0f)
        {
            flashTimer -= deltaTime;
            if (flashTimer <= 0f)
                renderer.color = baseColor;
        }

        bars.UpdateBar(bar, position, health / maxHealth);
    }

    // Al morir o desaparecer la unidad
    public void Detach(HealthBars bars)
    {
        renderer.color = baseColor; // importante: vuelve al pool con su color original
        bars.Release(bar);
        renderer = null;
        bar = null;
    }
}
