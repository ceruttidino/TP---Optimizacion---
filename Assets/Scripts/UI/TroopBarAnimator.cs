using UnityEngine;

public class TroopBarAnimator : IUpdatable
{
    private const float Duration = 0.35f;

    private RectTransform bar;
    private float shownY;     
    private float hiddenY;     
    private float progress;   
    private float target;

    public TroopBarAnimator(RectTransform bar)
    {
        this.bar = bar;
        shownY = bar.anchoredPosition.y;
        hiddenY = shownY - bar.rect.height - 10f;  
    }

    public void OnPhaseChanged(GamePhase phase)
    {
        if (phase == GamePhase.Combat)
            target = 1f;        
        else if (phase == GamePhase.Preparation)
            target = 0f;       
    }

    public void Tick(float deltaTime)
    {
        if (progress == target)
            return; 

        progress = Mathf.MoveTowards(progress, target, deltaTime / Duration);

        float eased = progress * progress * (3f - 2f * progress);

        Vector2 position = bar.anchoredPosition;
        position.y = Mathf.Lerp(shownY, hiddenY, eased);
        bar.anchoredPosition = position;
    }
}