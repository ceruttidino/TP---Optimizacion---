using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Serializable]
    public class HudRefs
    {
        public TMPro.TMP_Text HudText;
        public UnityEngine.UI.Button StartWaveButton;
        public UnityEngine.UI.Button RandomPlacementButton;
        public UnityEngine.UI.Image CastleHealthFill;          
        public UnityEngine.UI.Image CastleHealthChip;          
        public TMPro.TMP_Text CastleHealthText;
        public RectTransform CastleBarRoot;
    }

    [Serializable]
    public class TroopBarRefs
    {
        public RectTransform Root;
        public Transform SlotsContainer;
        public TroopSlotView SlotPrefab;
    }

    [Serializable]
    public class MainMenuRefs
    {
        public GameObject Root;
        public UnityEngine.UI.Button PlayButton;
        public UnityEngine.UI.Button QuitButton;
    }

    [Serializable]
    public class PopupRefs
    {
        public GameObject Root;
        public TMPro.TMP_Text Title;
        public UnityEngine.UI.Button PrimaryButton;
        public UnityEngine.UI.Button SecondaryButton;
    }

    public HudRefs Hud;
    public TroopBarRefs TroopBar;
    public MainMenuRefs MainMenu;
    public PopupRefs Popup;

    public void ShowMainMenu()
    {
        MainMenu.Root.SetActive(true);
        Popup.Root.SetActive(false);
    }

    public void HideMainMenu()
    {
        MainMenu.Root.SetActive(false);
    }

    public void ShowPopup(string title, string subtitle, Color titleColor, string primaryLabel, string secondaryLabel)
    {
        Popup.Root.SetActive(true);
        Popup.Title.text = title;
        Popup.Title.color = titleColor;
        SetButtonLabel(Popup.PrimaryButton, primaryLabel);
        SetButtonLabel(Popup.SecondaryButton, secondaryLabel);
    }

    public void HidePopup()
    {
        Popup.Root.SetActive(false);
    }

    private static void SetButtonLabel(UnityEngine.UI.Button button, string label)
    {
        button.GetComponentInChildren<TMPro.TMP_Text>().text = label;
    }
}