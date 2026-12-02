using UnityEngine;

public class HUDPresenter : IUpdatable
{
    private static readonly Color TextColor = new Color32(0xED, 0xED, 0xED, 0xFF);
    private static readonly Color MutedColor = new Color32(0x9A, 0xA3, 0xAD, 0xFF);

    private const string HudFormat =
        "<color=#9AA3AD>WAVE</color> {0:0}/{1:0}" +
        "<space=60px><color=#9AA3AD>CASTILLO</color> {2:0}/{3:0}" +
        "<space=60px><color=#F2C14E>{4:0} ORO</color>" +
        "<space=60px><color=#9AA3AD>INVASORES</color> {5:0}";
    private const string CountFormat = "x{0:0}";
    private const string BuyFormat = "COMPRAR\n{0:0} ORO";
    private const string UpgradeFormat = "MEJORAR\n{0:0} ORO";
    private const string MaxLevelText = "NIVEL\nMÁX";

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
    private int lastWave = -1;
    private int lastTotalWaves = -1;
    private int lastHealth = -1;
    private int lastMaxHealth = -1;
    private int lastMoney = -1;
    private int lastEnemiesLeft = -1;
    private int[] lastLevels;
    private int[] lastCounts;
    private string[] nameFormats;       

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
        lastLevels = new int[troopTypes.Length];                
        lastCounts = new int[troopTypes.Length];               
        nameFormats = new string[troopTypes.Length];          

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

            nameFormats[i] = troop.name + "  <color=#9AA3AD><size=70%>NV {0:0}</size></color>";
            slot.BuyText.SetText(BuyFormat, troop.BuyCost);     
            lastLevels[i] = -1;
            lastCounts[i] = -1;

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

        int wave = gameFlow.CurrentWave + 1;
        int totalWaves = gameFlow.TotalWaves;
        int health = Mathf.CeilToInt(nexus.Health);
        int maxHealth = Mathf.CeilToInt(nexus.MaxHealth);
        int money = currencyManager.Money;
        int enemiesLeft = enemies.AliveCount + waveSystem.RemainingToSpawn;

        if (wave != lastWave || totalWaves != lastTotalWaves || health != lastHealth ||
            maxHealth != lastMaxHealth || money != lastMoney || enemiesLeft != lastEnemiesLeft)
        {
            lastWave = wave;
            lastTotalWaves = totalWaves;
            lastHealth = health;
            lastMaxHealth = maxHealth;
            lastMoney = money;
            lastEnemiesLeft = enemiesLeft;

            view.Hud.HudText.SetText(HudFormat, wave, totalWaves, health, maxHealth, money, enemiesLeft);
        }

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

            if (level != lastLevels[i])
            {
                lastLevels[i] = level;
                slot.NameText.SetText(nameFormats[i], level);

                if (maxLevel)
                    slot.UpgradeText.SetText(MaxLevelText);
                else
                    slot.UpgradeText.SetText(UpgradeFormat, shopManager.GetUpgradeCost(troop));
            }

            if (count != lastCounts[i])
            {
                lastCounts[i] = count;
                slot.CountText.SetText(CountFormat, count);
                slot.CountText.color = count > 0 ? TextColor : MutedColor;
            }

            slot.SelectButton.interactable = preparing;
            slot.BuyButton.interactable = preparing;
            slot.UpgradeButton.interactable = preparing && !maxLevel;
        }

        view.Hud.RandomPlacementButton.gameObject.SetActive(preparing);
        view.Hud.RandomPlacementButton.interactable = anyAvailable;
    }
}