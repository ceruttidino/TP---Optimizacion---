using UnityEngine;
using UnityEngine.UIElements;

public class UnitFeedback
{
    private const float FlashDuration = 0.1f;

    private SpriteRenderer renderer;
    private SpriteRenderer bar;
    private Color baseColor;
    private float maxHealth;
    private float lastHealth;
    private float flashTimer;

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

    public void Tick(float deltaTime, float health, Vector2 position, HealthBars bars)
    {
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

    public void Detach(HealthBars bars)
    {
        renderer.color = baseColor;
        bars.Release(bar);
        renderer = null;
        bar = null;
    }
}
