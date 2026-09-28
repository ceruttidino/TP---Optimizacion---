using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Device;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private WaveConfig[] waves;
    [SerializeField] private Transform nexusView;
    [SerializeField] private Transform poolParent;
    [SerializeField] private TroopConfig[] troopTypes;
    [SerializeField] private UIManager uiManager;

    private CustomUpdateManager updateManager;
    private GameFlow gameFlow;
    private Nexus nexus;
    private EnemySystem enemies;
    private WaveSystem waveSystem;
    private Inventory inventory;
    private TroopSystem troops;
    private PlacementSystem placement;
    private PlacementPreview preview;
    private ProjectileSystem projectiles;
    private TargetingSystem targeting;
    private CurrencyManager currencyManager;            
    private TroopUpgrades troopUpgrades;      
    private ShopManager shopManager;
    private ScreenController screens;
    private HUDPresenter hudPresenter;
    private HealthBars healthBars;
    private NexusView nexusFeedback;

    private void Awake()
    {
        // 1) Crear las piezas y pasarle a cada una lo que necesita
        updateManager = new CustomUpdateManager(0.2f);
        gameFlow = new GameFlow(waves.Length);
        nexus = new Nexus(nexusView.position, 1f, gameSettings.NexusHealth);                          
        healthBars = new HealthBars(gameSettings.HealthBarPrefab, poolParent);                         
        nexusFeedback = new NexusView(nexus, nexusView.gameObject, healthBars);
        enemies = new EnemySystem(nexus, healthBars, poolParent);
        waveSystem = new WaveSystem(waves, enemies, nexus.Position, gameSettings.SpawnRadius);     

        inventory = new Inventory();
        for (int i = 0; i < troopTypes.Length; i++)
            inventory.Add(troopTypes[i], gameSettings.StartingTroopAmount);                            

        currencyManager = new CurrencyManager(gameSettings.StartingMoney);                                                
        troopUpgrades = new TroopUpgrades();
        shopManager = new ShopManager(currencyManager, inventory, troopUpgrades);

        projectiles = new ProjectileSystem(poolParent);
        troops = new TroopSystem(inventory, troopUpgrades, projectiles, healthBars, poolParent);
        targeting = new TargetingSystem(troops.Troops, enemies.Enemies, Camera.main);
        preview = new PlacementPreview(gameSettings.RangeCircleSprite);                                 
        placement = new PlacementSystem(gameFlow, troops, inventory, nexus, Camera.main, troopTypes, preview); 

        screens = new ScreenController(uiManager, gameFlow, updateManager);
        hudPresenter = new HUDPresenter(uiManager, gameFlow, nexus, currencyManager, enemies, waveSystem,
                                inventory, troopUpgrades, shopManager, placement, troopTypes);

        // 2) Conectar eventos: "cuando pase X, avisale a Y"
        gameFlow.PhaseChanged += OnPhaseChanged;
        gameFlow.PhaseChanged += screens.OnPhaseChanged;
        nexus.Destroyed += gameFlow.NexusDestroyed;
        waveSystem.Cleared += gameFlow.WaveCleared;
        enemies.EnemyKilled += OnEnemyKilled;

        // 3) Registrar en el Update Manager (el orden importa)
        updateManager.AddFast(placement);
        updateManager.AddFast(waveSystem);
        updateManager.AddFast(troops);
        updateManager.AddFast(enemies);
        updateManager.AddFast(projectiles);
        updateManager.AddFast(nexusFeedback);
        updateManager.AddSlow(targeting);
        updateManager.AddSlow(hudPresenter);
    }

    // El ÚNICO Update del proyecto
    private void Update()
    {
        ReadInput();
        updateManager.Tick(Time.deltaTime);
    }

    // la tienda y el reintento ahora son botones. Quedan solo atajos de teclado.
    private void ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            screens.TogglePause();

        if (updateManager.IsPaused)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
            gameFlow.StartWave();

        if (Input.GetKeyDown(KeyCode.K))
            enemies.RemoveAll(); // DEBUG: matar a todos (sacalo antes de entregar)
    }

    // Qué pasa en cada fase, todo en un solo lugar
    private void OnPhaseChanged(GamePhase phase)
    {
        bool combat = phase == GamePhase.Combat;
        enemies.IsActive = combat;
        troops.IsActive = combat;
        projectiles.IsActive = combat;

        if (combat)
        {
            troops.PrepareForCombat();   // aplica las mejoras compradas
            waveSystem.StartWave(gameFlow.CurrentWave);
        }
        else
        {
            waveSystem.Stop();
        }

        if (phase == GamePhase.Preparation)
        {
            enemies.RemoveAll();
            projectiles.RemoveAll();
            troops.ReturnAllToInventory();
            nexus.Repair();
        }
    }

    private void OnEnemyKilled(EnemyConfig enemy)
    {
        currencyManager.Add(enemy.ShardsDropAmount);
    }
}
