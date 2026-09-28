using System.Collections.Generic;
using UnityEngine;

public class Troop
{
    public TroopConfig Config;
    public GameObject View;
    public Vector2 Position;
    public float Health;
    public float Damage;
    public float AttackTimer;
    public Enemy Target; // enemigo al que va
    public UnitFeedback Feedback = new UnitFeedback();

    public bool IsAlive { get { return Health > 0f; } }
}

// tropas que estan en el mapa
public class TroopSystem : IUpdatable
{
    private Inventory inventory;
    private TroopUpgrades upgrades;
    private ProjectileSystem projectiles;
    private HealthBars bars;
    private Transform poolParent;
    private List<Troop> troops = new List<Troop>();
    private Dictionary<TroopConfig, Pool> pools = new Dictionary<TroopConfig, Pool>();

    public bool IsActive { get; set; }
    public List<Troop> Troops { get { return troops; } }

    public TroopSystem(Inventory inventory, TroopUpgrades upgrades, ProjectileSystem projectiles, HealthBars bars, Transform poolParent)
    {
        this.inventory = inventory;
        this.upgrades = upgrades;
        this.projectiles = projectiles;
        this.bars = bars;
        this.poolParent = poolParent;
    }

    public bool Place(TroopConfig config, Vector2 position)
    {
        if (!inventory.TryTake(config))
            return false;

        Troop troop = new Troop();
        troop.Config = config;
        troop.Position = position;
        troop.Health = config.MaxHealth;
        troop.View = GetPool(config).Get(position);
        troop.Feedback.Attach(troop.View, bars);
        troops.Add(troop);
        return true;
    }

    public void PrepareForCombat()
    {
        for (int i = 0; i < troops.Count; i++)
            ApplyStats(troops[i]);
    }

    // vida y daño = valor base del config * multiplicador de mejoras
    private void ApplyStats(Troop troop)
    {
        float multiplier = upgrades.GetMultiplier(troop.Config);
        troop.Health = troop.Config.MaxHealth * multiplier;
        troop.Damage = troop.Config.Damage * multiplier;
        troop.AttackTimer = 0f;
        troop.Feedback.SetMaxHealth(troop.Health);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = troops.Count - 1; i >= 0; i--)
        {
            Troop troop = troops[i];

            if (!troop.IsAlive)
            {
                Die(i);
                continue;
            }

            // flash si recibió daño + actualizar su barra
            troop.Feedback.Tick(deltaTime, troop.Health, troop.Position, bars);

            // Sin objetivo: se queda quieta hasta que el TargetingSystem le asigne uno
            if (troop.Target == null || !troop.Target.IsAlive)
                continue;

            // Lejos: caminar hacia el enemigo
            if (Vector2.Distance(troop.Position, troop.Target.Position) > troop.Config.AttackRange)
            {
                troop.Position = Vector2.MoveTowards(troop.Position, troop.Target.Position, troop.Config.Speed * deltaTime);
                troop.View.transform.position = troop.Position;
                continue;
            }

            // En rango: atacar cada AttackCooldown segundos
            troop.AttackTimer -= deltaTime;
            if (troop.AttackTimer > 0f)
                continue;

            troop.AttackTimer = troop.Config.AttackCooldown;
            Attack(troop);
        }
    }

    private void Attack(Troop troop)
    {
        // usa troop.Damage (con mejoras)
        if (troop.Config.ProjectilePrefab == null)
            troop.Target.Health -= troop.Damage;
        else
            projectiles.Fire(troop.Config.ProjectilePrefab, troop.Position, troop.Target, troop.Damage, troop.Config.ProjectileSpeed);
    }

    private void Die(int index)
    {
        Troop troop = troops[index];
        troop.Feedback.Detach(bars);
        GetPool(troop.Config).Release(troop.View);
        inventory.Add(troop.Config, 1); // las tropas muertas vuelven al inventario
        troops.RemoveAt(index);
    }

    // Todas las tropas del mapa vuelven al inventario (vivas o muertas)
    public void ReturnAllToInventory()
    {
        for (int i = 0; i < troops.Count; i++)
        {
            Troop troop = troops[i];
            troop.Health = 0f;
            troop.Feedback.Detach(bars);
            GetPool(troop.Config).Release(troop.View);
            inventory.Add(troop.Config, 1);
        }
        troops.Clear();
    }

    private Pool GetPool(TroopConfig config)
    {
        if (!pools.ContainsKey(config))
            pools[config] = new Pool(config.Prefab, poolParent);

        return pools[config];
    }
}
