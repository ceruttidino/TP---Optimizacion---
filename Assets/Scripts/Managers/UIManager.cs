using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public TMPro.TMP_Text HudText;
    public UnityEngine.UI.Button StartWaveButton;

    [Header("Barra de tropas")]
    public Transform SlotsContainer;
    public TroopSlotView SlotPrefab;

    [Header("Panel: menú, pausa, victoria y derrota")]
    public GameObject Panel;
    public TMPro.TMP_Text PanelTitle;
    public UnityEngine.UI.Button PrimaryButton;
    public TMPro.TMP_Text PrimaryText;
    public UnityEngine.UI.Button SecondaryButton;
    public TMPro.TMP_Text SecondaryText;

    public void ShowPanel(string title, string primaryLabel, string secondaryLabel)
    {
        Panel.SetActive(true);
        PanelTitle.text = title;
        PrimaryText.text = primaryLabel;
        SecondaryText.text = secondaryLabel;
    }

    public void HidePanel()
    {
        Panel.SetActive(false);
    }
}
