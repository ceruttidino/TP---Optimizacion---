using UnityEngine;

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
    private CameraShake cameraShake;
    private WaveButton waveButton;
    private WaveAnnouncer waveAnnouncer;
    private VfxSystem vfx;                           // NUEVO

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
        vfx = new VfxSystem(poolParent, updateManager);                                    // NUEVO

        screens = new ScreenController(uiManager, gameFlow, updateManager);
        hudPresenter = new HUDPresenter(uiManager, gameFlow, nexus, currencyManager, enemies, waveSystem,
                                        inventory, troopUpgrades, shopManager, placement, troopTypes);
        cameraShake = new CameraShake(Camera.main.transform);
        waveButton = new WaveButton(uiManager.StartWaveButton, gameFlow, updateManager);
        waveAnnouncer = new WaveAnnouncer(uiManager.transform);

        // 2) Conectar eventos: "cuando pase X, avisale a Y"
        gameFlow.PhaseChanged += OnPhaseChanged;
        gameFlow.PhaseChanged += screens.OnPhaseChanged;
        gameFlow.PhaseChanged += waveButton.OnPhaseChanged;
        nexus.Destroyed += gameFlow.NexusDestroyed;
        waveSystem.Cleared += gameFlow.WaveCleared;
        waveSystem.Cleared += OnWaveCleared;
        enemies.EnemyKilled += OnEnemyKilled;
        nexus.Damaged += OnNexusDamaged;
        nexus.Destroyed += OnNexusDestroyed;
        projectiles.Hit += OnHit;                    // NUEVO
        troops.MeleeHit += OnHit;                    // NUEVO (el mismo efecto para balas y golpes)

        // 3) Registrar en el Update Manager (el orden importa)
        updateManager.AddFast(placement);
        updateManager.AddFast(waveSystem);
        updateManager.AddFast(troops);
        updateManager.AddFast(enemies);
        updateManager.AddFast(projectiles);
        updateManager.AddFast(vfx);                  // NUEVO
        updateManager.AddFast(nexusFeedback);
        updateManager.AddFast(cameraShake);
        updateManager.AddFast(waveAnnouncer);
        updateManager.AddSlow(targeting);
        updateManager.AddSlow(hudPresenter);
    }

    // El ÚNICO Update del proyecto
    private void Update()
    {
        ReadInput();
        updateManager.Tick(Time.deltaTime);
    }

    private void ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            screens.TogglePause();

        if (updateManager.IsPaused)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
            gameFlow.StartWave();

        if (Input.GetKeyDown(KeyCode.F) && gameFlow.Phase == GamePhase.Combat)
            waveButton.ToggleSpeed();

        if (Input.GetKeyDown(KeyCode.K))
            enemies.RemoveAll(); // DEBUG: matar a todos (sacalo antes de entregar)
    }

    private void OnPhaseChanged(GamePhase phase)
    {
        bool combat = phase == GamePhase.Combat;
        enemies.IsActive = combat;
        troops.IsActive = combat;
        projectiles.IsActive = combat;

        if (combat)
        {
            troops.PrepareForCombat();
            waveSystem.StartWave(gameFlow.CurrentWave);
            waveAnnouncer.Show(GetWaveTitle());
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

    private string GetWaveTitle()
    {
        int number = gameFlow.CurrentWave + 1;
        if (number == gameFlow.TotalWaves)
            return "¡ÚLTIMA WAVE!";

        return "WAVE " + number;
    }

    private void OnWaveCleared()
    {
        if (gameFlow.Phase == GamePhase.Preparation)
            waveAnnouncer.Show("¡WAVE SUPERADA!");
    }

    // CAMBIADO: ahora recibe el Enemy (para saber dónde murió)
    private void OnEnemyKilled(Enemy enemy)
    {
        currencyManager.Add(enemy.Config.ShardsDropAmount);         // CAMBIADO: enemy.Config.
        vfx.Play(gameSettings.DeathVfx, enemy.Position);            // NUEVO: explosión

        if (enemy.Config.ShakeOnDeath > 0f)                         // CAMBIADO: enemy.Config.
            cameraShake.Shake(enemy.Config.ShakeOnDeath, 0.3f);
    }

    // NUEVO: chispazo donde pegó una bala o un golpe
    private void OnHit(Vector2 position)
    {
        vfx.Play(gameSettings.HitVfx, position);
    }

    private void OnNexusDamaged()
    {
        cameraShake.Shake(0.08f, 0.1f);
    }

    private void OnNexusDestroyed()
    {
        cameraShake.Shake(0.5f, 0.6f);
    }
}