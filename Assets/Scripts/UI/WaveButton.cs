using TMPro;
using UnityEngine.UI;

public class WaveButton
{
    private const float FastSpeed = 2f;

    private Button button;
    private TMP_Text label;
    private GameFlow gameFlow;
    private CustomUpdateManager updateManager;

    public WaveButton(Button button, GameFlow gameFlow, CustomUpdateManager updateManager)
    {
        this.button = button;
        this.gameFlow = gameFlow;
        this.updateManager = updateManager;

        label = button.GetComponentInChildren<TMP_Text>();

        button.onClick.AddListener(OnClicked);
        Refresh();
    }

    public void ToggleSpeed()
    {
        updateManager.TimeScale = updateManager.TimeScale > 1f ? 1f : FastSpeed;
        Refresh();
    }

    public void OnPhaseChanged(GamePhase phase)
    {
        Refresh();
    }

    private void OnClicked()
    {
        if (gameFlow.Phase == GamePhase.Preparation)
            gameFlow.StartWave();
        else if (gameFlow.Phase == GamePhase.Combat)
            ToggleSpeed();
    }

    private void Refresh()
    {
        bool preparing = gameFlow.Phase == GamePhase.Preparation;
        bool combat = gameFlow.Phase == GamePhase.Combat;

        button.gameObject.SetActive(preparing || combat);

        if (preparing)
            label.text = "Empezar wave";
        else
            label.text = updateManager.TimeScale > 1f ? "Velocidad x2" : "Velocidad x1";
    }
}
