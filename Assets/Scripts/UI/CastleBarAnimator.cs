using UnityEngine;
public class CastleBarAnimator : IUpdatable
{
    private const float Duration = 0.35f;

    private RectTransform panel;
    private Vector2 shownPosition;
    private Vector2 hiddenPosition;
    private float progress;     
    private float target;

    public CastleBarAnimator(RectTransform panel)
    {
        this.panel = panel;
        shownPosition = panel.anchoredPosition;                                    
        hiddenPosition = shownPosition - new Vector2(0f, panel.rect.height + 40f); 
        panel.anchoredPosition = hiddenPosition;                                   
    }

    public void OnPhaseChanged(GamePhase phase)
    {
        target = phase == GamePhase.Combat ? 1f : 0f;
    }

    public void Tick(float deltaTime)
    {
        if (progress == target)
            return;                                                                 

        progress = Mathf.MoveTowards(progress, target, deltaTime / Duration);
        float t = progress * progress * (3f - 2f * progress);                       
        panel.anchoredPosition = Vector2.LerpUnclamped(hiddenPosition, shownPosition, t);
    }
}