using UnityEngine;

public class HUDPresenter : IUpdatable
{
    // NUEVO: colores de la paleta
    private static readonly Color TextColor = new Color32(0xED, 0xED, 0xED, 0xFF);
    private static readonly Color MutedColor = new Color32(0x9A, 0xA3, 0xAD, 0xFF);

    private UIManager view;
    private GameFlow gameFlow;
    private Nexus nexus;
    private CurrencyManager currencyManager;
    private IEnemySpawner enemies;
    private WaveSystem waveSystem;
    private Inventory inventory;
    private TroopUpgrades troopUpgrades;
    private ShopManager shopManager;
    private PlacementSystem placement;
    private TroopConfig[] troopTypes;
    private TroopSlotView[] slots;

    public HUDPresenter(UIManager view, GameFlow gameFlow, Nexus nexus, CurrencyManager currencyManager,
                        IEnemySpawner enemies, WaveSystem waveSystem, Inventory inventory, TroopUpgrades troopUpgrades,
                        ShopManager shopManager, PlacementSystem placement, TroopConfig[] troopTypes)
    {
        this.view = view;
        this.gameFlow = gameFlow;
        this.nexus = nexus;
        this.currencyManager = currencyManager;
        this.enemies = enemies;
        this.waveSystem = waveSystem;
        this.inventory = inventory;
        this.troopUpgrades = troopUpgrades;
        this.shopManager = shopManager;
        this.placement = placement;
        this.troopTypes = troopTypes;

        CreateSlots();
        view.Hud.RandomPlacementButton.onClick.AddListener(() => { placement.PlaceAllRandom(); Refresh(); });
        Refresh();
    }

    private void CreateSlots()
    {
        slots = new TroopSlotView[troopTypes.Length];

        for (int i = 0; i < troopTypes.Length; i++)
        {
            int index = i;
            TroopConfig troop = troopTypes[i];

            TroopSlotView slot = Object.Instantiate(view.TroopBar.SlotPrefab, view.TroopBar.SlotsContainer);

            SpriteRenderer troopSprite = troop.Prefab.GetComponentInChildren<SpriteRenderer>();
            if (troopSprite != null)
            {
                slot.Icon.sprite = troopSprite.sprite;
                slot.Icon.color = troopSprite.color;
            }

            slot.SelectButton.onClick.AddListener(() => { placement.Select(index); Refresh(); });
            slot.BuyButton.onClick.AddListener(() => { shopManager.TryBuy(troop); Refresh(); });
            slot.UpgradeButton.onClick.AddListener(() => { shopManager.TryUpgrade(troop); Refresh(); });

            slots[i] = slot;
        }
    }

    public void Tick(float deltaTime)
    {
        Refresh();
    }

    private void Refresh()
    {
        bool preparing = gameFlow.Phase == GamePhase.Preparation;
        int enemiesLeft = enemies.AliveCount + waveSystem.RemainingToSpawn;

        view.Hud.HudText.text =
            "<color=#9AA3AD>WAVE</color> " + (gameFlow.CurrentWave + 1) + "/" + gameFlow.TotalWaves +
            "<space=60px><color=#9AA3AD>REFUGIO</color> " + Mathf.CeilToInt(nexus.Health) + "/" + Mathf.CeilToInt(nexus.MaxHealth) +
            "<space=60px><color=#F2C14E>$" + currencyManager.Money + "</color>" +
            "<space=60px><color=#9AA3AD>ZOMBIES</color> " + enemiesLeft;

        bool anyAvailable = false;

        for (int i = 0; i < slots.Length; i++)
        {
            TroopConfig troop = troopTypes[i];
            TroopSlotView slot = slots[i];
            int level = troopUpgrades.GetLevel(troop);
            bool maxLevel = level >= TroopUpgrades.MaxLevel;
            int count = inventory.GetCount(troop);

            if (count > 0)
                anyAvailable = true;

            slot.SelectedMark.SetActive(preparing && troop == placement.Selected);

            slot.NameText.text = troop.name + "  <color=#9AA3AD><size=70%>NV " + level + "</size></color>";

            slot.CountText.text = "x" + count;
            slot.CountText.color = count > 0 ? TextColor : MutedColor;

            slot.BuyText.text = "COMPRAR\n$" + troop.BuyCost;
            slot.UpgradeText.text = maxLevel ? "NIVEL\nMÁX" : "MEJORAR\n$" + shopManager.GetUpgradeCost(troop);

            slot.SelectButton.interactable = preparing;
            slot.BuyButton.interactable = preparing;
            slot.UpgradeButton.interactable = preparing && !maxLevel;
        }

        view.Hud.RandomPlacementButton.gameObject.SetActive(preparing);
        view.Hud.RandomPlacementButton.interactable = anyAvailable;
    }
}