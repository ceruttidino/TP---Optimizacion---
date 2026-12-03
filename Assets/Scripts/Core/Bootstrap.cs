using UnityEngine;                                 

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private WaveConfig[] waves;
    [SerializeField] private Transform nexusView;
    [SerializeField] private Transform poolParent;
    [SerializeField] private TroopConfig[] troopTypes;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private DebugSettings debugSettings;
    [SerializeField] private SoundSettings soundSettings;                  

    private CustomUpdateManager updateManager;
    private PlayArea playArea;                     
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
    private VfxSystem vfx;
    private SeparationSystem separation;
    private NexusObstacleSystem nexusObstacle;
    private DamageNumberSystem damageNumbers;
    private BloodSystem blood;
    private TroopBarAnimator troopBarAnimator;
    private CastleHealthBar castleHealthBar;
    private CastleBarAnimator castleBarAnimator;
    private SoundSystem sound;                                             

    private void Awake()
    {
        Pool.PoolingEnabled = debugSettings.UsePooling;               
        updateManager = new CustomUpdateManager(0.2f);
        playArea = new PlayArea(Camera.main, gameSettings.BottomBarScreenFraction);                 
        nexusView.position = playArea.Playable.center;                                             

        gameFlow = new GameFlow(waves.Length);
        nexus = new Nexus(nexusView.position, gameSettings.NexusRadius, gameSettings.NexusHealth);  
        healthBars = new HealthBars(gameSettings.HealthBarPrefab, poolParent);
        nexusFeedback = new NexusView(nexus, nexusView.gameObject, healthBars);
        enemies = new EnemySystem(nexus, healthBars, poolParent);
        separation = new SeparationSystem(enemies.Enemies, playArea.Visible, gameSettings.SpawnMargin + 1f);
        waveSystem = new WaveSystem(waves, enemies, playArea, gameSettings.SpawnMargin);           

        inventory = new Inventory();
        for (int i = 0; i < troopTypes.Length; i++)
            inventory.Add(troopTypes[i], gameSettings.StartingTroopAmount);

        currencyManager = new CurrencyManager(gameSettings.StartingMoney);
        troopUpgrades = new TroopUpgrades();
        shopManager = new ShopManager(currencyManager, inventory, troopUpgrades);

        projectiles = new ProjectileSystem(poolParent, enemies.Enemies);
        troops = new TroopSystem(inventory, troopUpgrades, projectiles, healthBars, poolParent);
        nexusObstacle = new NexusObstacleSystem(nexus, enemies.Enemies, troops.Troops);
        targeting = new TargetingSystem(troops.Troops, enemies.Enemies, Camera.main);
        preview = new PlacementPreview(gameSettings.RangeCircleSprite);
        placement = new PlacementSystem(gameFlow, troops, inventory, nexus, Camera.main, troopTypes, preview, playArea);  
        vfx = new VfxSystem(poolParent, updateManager);
        damageNumbers = new DamageNumberSystem(poolParent);
        blood = new BloodSystem(gameSettings.RangeCircleSprite, poolParent); 

        screens = new ScreenController(uiManager, gameFlow, updateManager);
        hudPresenter = new HUDPresenter(uiManager, gameFlow, nexus, currencyManager, enemies, waveSystem,
                                        inventory, troopUpgrades, shopManager, placement, troopTypes);
        castleHealthBar = new CastleHealthBar(nexus, uiManager.Hud.CastleHealthFill,
                                              uiManager.Hud.CastleHealthChip, uiManager.Hud.CastleHealthText); 
        cameraShake = new CameraShake(Camera.main.transform);
        waveButton = new WaveButton(uiManager.Hud.StartWaveButton, gameFlow, updateManager);
        waveAnnouncer = new WaveAnnouncer(uiManager.transform);
        troopBarAnimator = new TroopBarAnimator(uiManager.TroopBar.Root);
        castleBarAnimator = new CastleBarAnimator(uiManager.Hud.CastleBarRoot);
        sound = new SoundSystem(soundSettings, transform);                 

        gameFlow.PhaseChanged += OnPhaseChanged;
        gameFlow.PhaseChanged += screens.OnPhaseChanged;
        gameFlow.PhaseChanged += waveButton.OnPhaseChanged;
        gameFlow.PhaseChanged += troopBarAnimator.OnPhaseChanged;
        gameFlow.PhaseChanged += castleBarAnimator.OnPhaseChanged;
        gameFlow.PhaseChanged += sound.OnPhaseChanged;                     
        updateManager.PausedChanged += sound.OnPausedChanged;              
        projectiles.Fired += OnProjectileFired;                            
        projectiles.Hit += OnProjectileHitSound;                           
        troops.MeleeHit += OnMeleeHitSound;                               
        nexus.Destroyed += gameFlow.NexusDestroyed;
        waveSystem.Cleared += gameFlow.WaveCleared;
        waveSystem.Cleared += OnWaveCleared;
        enemies.EnemyKilled += OnEnemyKilled;
        nexus.Damaged += OnNexusDamaged;
        nexus.Destroyed += OnNexusDestroyed;
        projectiles.Hit += OnHit;
        troops.MeleeHit += OnHit;
        projectiles.Exploded += OnExplosion;

        updateManager.AddFast(placement);
        updateManager.AddFast(waveSystem);
        updateManager.AddFast(troops);
        updateManager.AddFast(enemies);
        updateManager.AddFast(separation);
        updateManager.AddFast(nexusObstacle);
        updateManager.AddFast(projectiles);
        updateManager.AddFast(vfx);
        updateManager.AddFast(damageNumbers);
        updateManager.AddFast(nexusFeedback);
        updateManager.AddFast(cameraShake);
        updateManager.AddFast(waveAnnouncer);
        updateManager.AddFast(troopBarAnimator);
        updateManager.AddFast(castleHealthBar);
        updateManager.AddFast(castleBarAnimator);
        updateManager.AddFast(sound);                                     
        updateManager.AddSlow(targeting);
        updateManager.AddSlow(hudPresenter);
    }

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

        if (debugSettings.EnableDebugKeys)
        {
            if (Input.GetKeyDown(KeyCode.K))
                enemies.RemoveAll();            

            if (Input.GetKeyDown(KeyCode.T))
                SpawnStressTest();              
        }
    }

    private void SpawnStressTest()
    {
        if (gameFlow.Phase != GamePhase.Combat || debugSettings.StressEnemy == null)
            return;

        for (int i = 0; i < debugSettings.StressCount; i++)
            enemies.Spawn(debugSettings.StressEnemy, playArea.RandomPointOutside(gameSettings.SpawnMargin));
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
            blood.Clear();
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
        int bonus = waveSystem.Current.ClearBonus;               
        currencyManager.Add(bonus);                             

        if (gameFlow.Phase == GamePhase.Preparation)
            waveAnnouncer.Show("¡WAVE SUPERADA!  +" + bonus + " ORO");   
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        currencyManager.Add(enemy.Config.ShardsDropAmount);
        vfx.Play(gameSettings.DeathVfx, enemy.Position);
        blood.Splat(enemy.Position, enemy.Radius * 2.5f);                    

        if (enemy.Config.ShakeOnDeath > 0f)
        {
            cameraShake.Shake(enemy.Config.ShakeOnDeath, 0.3f);
            updateManager.HitStop(enemy.Config.ShakeOnDeath * 0.3f);
        }
    }

    private void OnHit(Vector2 position, float damage)
    {
        vfx.Play(gameSettings.HitVfx, position);
        damageNumbers.Show(position, damage);
    }
    
    private void OnProjectileFired(bool explosive)
    {
        if (!explosive)
            sound.PlayBow();                    
    }

    private void OnProjectileHitSound(Vector2 position, float damage)
    {
        sound.PlayArrowHit();
    }

    private void OnMeleeHitSound(Vector2 position, float damage)
    {
        sound.PlaySwordHit();
    }

    private void OnExplosion(Vector2 position, float radius)
    {
        vfx.Play(gameSettings.DeathVfx, position);
        cameraShake.Shake(0.12f, 0.15f);
    }

    private void OnNexusDamaged()
    {
        cameraShake.Shake(0.08f, 0.1f);
        sound.PlayCastleHit();                                             
    }

    private void OnNexusDestroyed()
    {
        cameraShake.Shake(0.5f, 0.6f);
        updateManager.HitStop(0.15f); 
    }
}