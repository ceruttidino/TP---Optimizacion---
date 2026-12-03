using UnityEngine;

public class CastleHealthBar : IUpdatable
{
    private const float ChipDelay = 0.4f;       
    private const float ChipSpeed = 0.6f;       

    private Nexus nexus;
    private UnityEngine.UI.Image fill;
    private UnityEngine.UI.Image chip;
    private TMPro.TMP_Text text;
    private float chipTimer;
    private int lastHealth = -1;

    public CastleHealthBar(Nexus nexus, UnityEngine.UI.Image fill, UnityEngine.UI.Image chip, TMPro.TMP_Text text)
    {
        this.nexus = nexus;
        this.fill = fill;
        this.chip = chip;
        this.text = text;
    }

    public void Tick(float deltaTime)
    {
        float ratio = Mathf.Clamp01(nexus.Health / nexus.MaxHealth);

        if (ratio < fill.fillAmount)
            chipTimer = ChipDelay;              

        fill.fillAmount = ratio;                

        if (chip.fillAmount < ratio)
            chip.fillAmount = ratio;            
        else if (chipTimer > 0f)
            chipTimer -= deltaTime;
        else
            chip.fillAmount = Mathf.MoveTowards(chip.fillAmount, ratio, ChipSpeed * deltaTime);

        int health = Mathf.CeilToInt(nexus.Health);
        if (health != lastHealth)
        {
            lastHealth = health;
            text.SetText("{0:0} / {1:0}", health, Mathf.CeilToInt(nexus.MaxHealth));
        }
    }
}