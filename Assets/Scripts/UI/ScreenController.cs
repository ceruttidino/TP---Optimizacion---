using UnityEngine;
using UnityEngine.Device;
using UnityEngine.SceneManagement;

public class ScreenController
{
    private enum Screen { MainMenu, Playing, Paused, Defeat, Victory }

    private UIManager uiManager;
    private GameFlow gameFlow;
    private CustomUpdateManager updateManager;
    private Screen screen;

    public ScreenController(UIManager uiManager, GameFlow gameFlow, CustomUpdateManager updateManager)
    {
        this.uiManager = uiManager;
        this.gameFlow = gameFlow;
        this.updateManager = updateManager;

        uiManager.PrimaryButton.onClick.AddListener(OnPrimaryClicked);
        uiManager.SecondaryButton.onClick.AddListener(OnSecondaryClicked);

        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        screen = Screen.MainMenu;
        updateManager.Pause(); // el juego no corre mientras estás en el menú
        uiManager.ShowPanel("OUTPOST", "Jugar", "Salir");
    }

    // Lo llama el Bootstrap cuando tocás Escape
    public void TogglePause()
    {
        if (screen == Screen.Playing)
        {
            screen = Screen.Paused;
            updateManager.Pause();
            uiManager.ShowPanel("PAUSA", "Reanudar", "Menú");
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
            uiManager.ShowPanel("DERROTA", "Reintentar", "Menú");
        }
        else if (phase == GamePhase.Victory)
        {
            screen = Screen.Victory;
            uiManager.ShowPanel("¡VICTORIA!", "Menú", "Salir");
        }
    }

    private void OnPrimaryClicked()
    {
        switch (screen)
        {
            case Screen.MainMenu:   // "Jugar"
            case Screen.Paused:     // "Reanudar"
                ResumeGame();
                break;

            case Screen.Defeat:     // "Reintentar"
                screen = Screen.Playing;
                uiManager.HidePanel();
                gameFlow.Retry();
                break;

            case Screen.Victory:    // "Menú"
                ReloadScene();
                break;
        }
    }

    private void OnSecondaryClicked()
    {
        switch (screen)
        {
            case Screen.MainMenu:   // "Salir"
            case Screen.Victory:
                QuitGame();
                break;

            case Screen.Paused:     // "Menú"
            case Screen.Defeat:
                ReloadScene();
                break;
        }
    }

    private void ResumeGame()
    {
        screen = Screen.Playing;
        updateManager.Resume();
        uiManager.HidePanel();
    }

    // Volver al menú = recargar la escena. Todo se crea de cero y arranca en el menú.
    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // en el editor, frena el Play
#else
        Application.Quit();
#endif
    }
}
