using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenController
{
    private enum Screen { MainMenu, Playing, Paused, Defeat, Victory }

    private static readonly Color NeutralColor = new Color32(0x3B, 0x2A, 0x1A, 0xFF);
    private static readonly Color DefeatColor = new Color32(0xB0, 0x30, 0x30, 0xFF);
    private static readonly Color VictoryColor = new Color32(0x2E, 0x7D, 0x32, 0xFF);

    private UIManager view;
    private GameFlow gameFlow;
    private CustomUpdateManager updateManager;
    private Screen screen;

    public ScreenController(UIManager view, GameFlow gameFlow, CustomUpdateManager updateManager)
    {
        this.view = view;
        this.gameFlow = gameFlow;
        this.updateManager = updateManager;

        view.MainMenu.PlayButton.onClick.AddListener(StartGame);
        view.MainMenu.QuitButton.onClick.AddListener(QuitGame);

        view.Popup.PrimaryButton.onClick.AddListener(OnPrimaryClicked);
        view.Popup.SecondaryButton.onClick.AddListener(OnSecondaryClicked);

        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        screen = Screen.MainMenu;
        updateManager.Pause();
        view.ShowMainMenu();
    }

    private void StartGame()
    {
        view.HideMainMenu();
        ResumeGame();
    }

    public void TogglePause()
    {
        if (screen == Screen.Playing)
        {
            screen = Screen.Paused;
            updateManager.Pause();
            view.ShowPopup("PAUSA", "El asedio está en pausa.", NeutralColor, "Reanudar", "Menú principal");
        }
        else if (screen == Screen.Paused)
        {
            ResumeGame();
        }
    }

    public void OnPhaseChanged(GamePhase phase)
    {
        if (phase == GamePhase.Defeat)
        {
            screen = Screen.Defeat;
            updateManager.Pause();
            string subtitle = "Llegaste a la wave " + (gameFlow.CurrentWave + 1) + ". Conservás tu dinero y tus tropas.";
            view.ShowPopup("EL CASTILLO CAYÓ", subtitle, DefeatColor, "Reintentar wave", "Menú principal");
        }
        else if (phase == GamePhase.Victory)
        {
            screen = Screen.Victory;
            updateManager.Pause();
            string subtitle = "Resististe las " + gameFlow.TotalWaves + " waves.";
            view.ShowPopup("¡VICTORIA!", subtitle, VictoryColor, "Menú principal", "Salir");
        }
    }
    private void OnPrimaryClicked()
    {
        switch (screen)
        {
            case Screen.Paused:
                ResumeGame();
                break;

            case Screen.Defeat:
                screen = Screen.Playing;
                view.HidePopup();
                updateManager.Resume();
                gameFlow.Retry();
                break;

            case Screen.Victory:
                ReloadScene();
                break;
        }
    }

    private void OnSecondaryClicked()
    {
        switch (screen)
        {
            case Screen.Paused:
            case Screen.Defeat:
                ReloadScene();
                break;

            case Screen.Victory:
                QuitGame();
                break;
        }
    }

    private void ResumeGame()
    {
        screen = Screen.Playing;
        updateManager.Resume();
        view.HidePopup();
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}