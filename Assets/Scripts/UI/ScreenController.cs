using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenController
{
    private enum Screen { MainMenu, Playing, Paused, Defeat, Victory }

    private static readonly Color NeutralColor = new Color32(0xED, 0xED, 0xED, 0xFF);
    private static readonly Color DefeatColor = new Color32(0xE0, 0x48, 0x48, 0xFF);
    private static readonly Color VictoryColor = new Color32(0xF2, 0xC1, 0x4E, 0xFF);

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
            view.ShowPopup("PAUSA", "Tomate un respiro. Los zombies esperan.", NeutralColor, "Reanudar", "Menú principal");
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
            string subtitle = "Llegaste a la wave " + (gameFlow.CurrentWave + 1) + ". Conservás tu dinero y tus tropas.";
            view.ShowPopup("EL REFUGIO CAYÓ", subtitle, DefeatColor, "Reintentar wave", "Menú principal");
        }
        else if (phase == GamePhase.Victory)
        {
            screen = Screen.Victory;
            string subtitle = "Resististe las " + gameFlow.TotalWaves + " waves.";
            view.ShowPopup("¡SOBREVIVISTE!", subtitle, VictoryColor, "Menú principal", "Salir");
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