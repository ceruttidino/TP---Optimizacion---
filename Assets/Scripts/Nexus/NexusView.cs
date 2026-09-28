using UnityEngine;

public class NexusView : IUpdatable
{
    private Nexus nexus;
    private HealthBars bars;
    private UnitFeedback feedback = new UnitFeedback();

    public NexusView(Nexus nexus, GameObject view, HealthBars bars)
    {
        this.nexus = nexus;
        this.bars = bars;
        feedback.Attach(view, bars);
        feedback.SetMaxHealth(nexus.MaxHealth);
    }

    public void Tick(float deltaTime)
    {
        // La barra un poco más arriba, porque el nexo es más grande
        Vector2 barPosition = nexus.Position + new Vector2(0f, 0.6f);
        feedback.Tick(deltaTime, nexus.Health, barPosition, bars);
    }
}
