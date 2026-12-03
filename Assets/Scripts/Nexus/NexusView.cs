using UnityEngine;

public class NexusView : IUpdatable
{
    private const float FlashDuration = 0.25f;                                   
    private static readonly Color FlashColor = new Color(1f, 0.3f, 0.3f);        

    private Nexus nexus;
    private SpriteRenderer spriteRenderer;                                       
    private float lastHealth;                                                   
    private float flashTimer;                                                    

    public NexusView(Nexus nexus, GameObject view, HealthBars bars)
    {
        this.nexus = nexus;
        spriteRenderer = view.GetComponentInChildren<SpriteRenderer>();         
        lastHealth = nexus.Health;                                               
    }

    public void Tick(float deltaTime)
    {
        if (nexus.Health < lastHealth)
            flashTimer = FlashDuration;

        lastHealth = nexus.Health;                                               

        if (flashTimer <= 0f)
            return;

        flashTimer -= deltaTime;
        float t = Mathf.Max(0f, flashTimer) / FlashDuration;
        spriteRenderer.color = Color.Lerp(Color.white, FlashColor, t);
    }
}