using UnityEngine;

public class HUDPresenter : IUpdatable
{
    private UIManager uiManager;
    private GameFlow gameFlow;
    private Nexus nexus;
    private CurrencyManager currencyManager;
    private IEnemySpawner enemies;
    private WaveSystem waves;
    private Inventory inventory;
    private TroopUpgrades troopUpgrades;
    private ShopManager shopManager;
    private PlacementSystem placement;
    private TroopConfig[] troopTypes;
    private TroopSlotView[] troopSlots;

    public HUDPresenter(UIManager uiManager, GameFlow gameFlow, Nexus nexus, CurrencyManager currencyManager, IEnemySpawner enemies, WaveSystem waves,
                        Inventory inventory, TroopUpgrades troopUpgrades, ShopManager shopManager, PlacementSystem placement, TroopConfig[] troopTypes)
    {
        this.uiManager = uiManager;
        this.gameFlow = gameFlow;
        this.nexus = nexus;
        this.currencyManager = currencyManager;
        this.enemies = enemies;
        this.waves = waves;
        this.inventory = inventory;
        this.troopUpgrades = troopUpgrades;
        this.shopManager = shopManager;
        this.placement = placement;
        this.troopTypes = troopTypes;

        uiManager.StartWaveButton.onClick.AddListener(gameFlow.StartWave);
        CreateSlots();
        Refresh();
    }

    // Crea un casillero por cada tipo de tropa (se hace una sola vez, al arrancar)
    private void CreateSlots()
    {
        troopSlots = new TroopSlotView[troopTypes.Length];

        for (int i = 0; i < troopTypes.Length; i++)
        {
            // Copias locales: cada botón tiene que acordarse de SU tropa
            int index = i;
            TroopConfig troop =troopTypes[i];

            TroopSlotView slot = Object.Instantiate(uiManager.SlotPrefab, uiManager.SlotsContainer);
            slot.SelectButton.onClick.AddListener(() => { placement.Select(index); Refresh(); });
            slot.BuyButton.onClick.AddListener(() => { shopManager.TryBuy(troop); Refresh(); });
            slot.UpgradeButton.onClick.AddListener(() => { shopManager.TryUpgrade(troop); Refresh(); });

            troopSlots[i] = slot;
        }
    }

    public void Tick(float deltaTime)
    {
        Refresh();
    }

    private void Refresh()
    {
        bool preparing = gameFlow.Phase == GamePhase.Preparation;
        int enemiesLeft = enemies.AliveCount + waves.RemainingToSpawn;

        uiManager.HudText.text =
            "Wave " + (gameFlow.CurrentWave + 1) + "/" + gameFlow.TotalWaves +
            "     Nexo " + Mathf.CeilToInt(nexus.Health) + "/" + Mathf.CeilToInt(nexus.MaxHealth) +
            "     $" + currencyManager.Money +
            "     Enemigos: " + enemiesLeft;

        uiManager.StartWaveButton.gameObject.SetActive(preparing);

        for (int i = 0; i < troopSlots.Length; i++)
        {
            TroopConfig troop = troopTypes[i];
            TroopSlotView slot = troopSlots[i];
            int level = troopUpgrades.GetLevel(troop);
            bool maxLevel = level >= TroopUpgrades.MaxLevel;

            // Marca con ">" la tropa seleccionada
            slot.NameText.text = (troop == placement.Selected ? "> " : "") + troop.name + " Nv" + level;
            slot.CountText.text = "x" + inventory.GetCount(troop);
            slot.BuyText.text = "Comprar $" + troop.BuyCost;
            slot.UpgradeText.text = maxLevel ? "Nivel MAX" : "Mejorar $" + shopManager.GetUpgradeCost(troop);

            // Solo se compra, mejora y elige en preparación
            slot.SelectButton.interactable = preparing;
            slot.BuyButton.interactable = preparing;
            slot.UpgradeButton.interactable = preparing && !maxLevel;
        }
    }
}
