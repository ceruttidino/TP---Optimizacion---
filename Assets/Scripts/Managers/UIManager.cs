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

    private TMPro.TMP_Text subtitleLabel;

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
        EnsureSubtitle().text = subtitle;
        SetButtonLabel(Popup.PrimaryButton, primaryLabel);
        SetButtonLabel(Popup.SecondaryButton, secondaryLabel);
    }

    private TMPro.TMP_Text EnsureSubtitle()
    {
        if (subtitleLabel != null)
            return subtitleLabel;

        Transform card = Popup.Title.transform.parent;
        Transform existing = card.Find("Subtitle");
        if (existing != null && existing.TryGetComponent(out TMPro.TMP_Text found))
        {
            subtitleLabel = found;
            return subtitleLabel;
        }

        GameObject obj = new GameObject("Subtitle", typeof(RectTransform));
        obj.layer = Popup.Title.gameObject.layer;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.SetParent(card, false);
        rect.SetSiblingIndex(Popup.Title.transform.GetSiblingIndex() + 1);
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -145f);
        rect.sizeDelta = new Vector2(480f, 110f);

        TMPro.TextMeshProUGUI label = obj.AddComponent<TMPro.TextMeshProUGUI>();
        label.font = Popup.Title.font;
        label.fontSharedMaterial = Popup.Title.fontSharedMaterial;
        label.fontSize = 22f;
        label.alignment = TMPro.TextAlignmentOptions.Center;
        label.color = new Color(0.96f, 0.9f, 0.78f, 1f);
        label.raycastTarget = false;
        label.textWrappingMode = TMPro.TextWrappingModes.Normal;

        subtitleLabel = label;
        return subtitleLabel;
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