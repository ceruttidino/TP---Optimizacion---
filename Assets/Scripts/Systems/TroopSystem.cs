using System.Collections.Generic;
using UnityEngine;
using System;

public class Troop
{
    public TroopConfig Config;
    public GameObject View;
    public Vector2 Position;
    public float Health;
    public float Damage;
    public float AttackTimer;
    public float Radius;
    public Enemy Target;
    public UnitFeedback Feedback = new UnitFeedback();

    public bool IsAlive { get { return Health > 0f; } }
}

public class TroopSystem : IUpdatable
{
    private Inventory _inventory;
    private TroopUpgrades _upgrades;
    private ProjectileSystem projectiles;
    private HealthBars _bars;
    private Transform _poolParent;
    private List<Troop> _troops = new List<Troop>();
    private Dictionary<TroopConfig, Pool> _pools = new Dictionary<TroopConfig, Pool>();

    public bool IsActive { get; set; }

    public event Action<Vector2, float> MeleeHit; 
    public List<Troop> Troops { get { return _troops; } }

    public TroopSystem(Inventory inventory, TroopUpgrades upgrades, ProjectileSystem projectiles, HealthBars bars, Transform poolParent)
    {
        _inventory = inventory;
        _upgrades = upgrades;
        this.projectiles = projectiles;
        _bars = bars;
        _poolParent = poolParent;
    }

    public bool Place(TroopConfig config, Vector2 position)
    {
        if (!_inventory.TryTake(config))
            return false;

        Troop troop = new Troop();
        troop.Config = config;
        troop.Position = position;
        troop.View = GetPool(config).Get(position);
        troop.Feedback.Attach(troop.View, _bars);
        ApplyStats(troop);
        troop.Radius = config.Prefab.transform.localScale.x * 0.5f;
        _troops.Add(troop);
        return true;
    }

    public void PrepareForCombat()
    {
        for (int i = 0; i < _troops.Count; i++)
            ApplyStats(_troops[i]);
    }

    private void ApplyStats(Troop troop)
    {
        float multiplier = _upgrades.GetMultiplier(troop.Config);
        troop.Health = troop.Config.MaxHealth * multiplier;
        troop.Damage = troop.Config.Damage * multiplier;
        troop.AttackTimer = 0f;
        troop.Feedback.SetMaxHealth(troop.Health);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = _troops.Count - 1; i >= 0; i--)
        {
            Troop troop = _troops[i];

            if (!troop.IsAlive)
            {
                Die(i);
                continue;
            }

            troop.Feedback.Tick(deltaTime, troop.Health, troop.Position, _bars);

            if (troop.Target == null || !troop.Target.IsAlive)
                continue;

            Facing.Rotate(troop.View.transform, troop.Target.Position - troop.Position);

            if (Vector2.Distance(troop.Position, troop.Target.Position) > troop.Config.AttackRange)
            {
                troop.Position = Vector2.MoveTowards(troop.Position, troop.Target.Position, troop.Config.Speed * deltaTime);
                troop.View.transform.position = troop.Position;
                continue;
            }

            troop.AttackTimer -= deltaTime;
            if (troop.AttackTimer > 0f)
                continue;

            troop.AttackTimer = troop.Config.AttackCooldown;
            Attack(troop);
        }
    }

    private void Attack(Troop troop)
    {
        ProjectileSettings projectile = troop.Config.Projectile; 

        if (projectile.Prefab == null)
        {
            troop.Target.Health -= troop.Damage;
            troop.Target.Push(troop.Target.Position - troop.Position, troop.Damage * 0.75f);
            MeleeHit?.Invoke(troop.Target.Position, troop.Damage);
        }
        else
        {
            projectiles.Fire(projectile.Prefab, troop.Position, troop.Target, troop.Damage, projectile.Speed, projectile.ExplosionRadius);
        }
    }

    private void Die(int index)
    {
        Troop troop = _troops[index];
        troop.Feedback.Detach(_bars);
        GetPool(troop.Config).Release(troop.View);
        _inventory.Add(troop.Config, 1);
        _troops.RemoveAt(index);
    }

    public void ReturnAllToInventory()
    {
        for (int i = 0; i < _troops.Count; i++)
        {
            Troop troop = _troops[i];
            troop.Health = 0f;
            troop.Feedback.Detach(_bars);
            GetPool(troop.Config).Release(troop.View);
            _inventory.Add(troop.Config, 1);
        }
        _troops.Clear();
    }

    private Pool GetPool(TroopConfig config)
    {
        if (!_pools.ContainsKey(config))
            _pools[config] = new Pool(config.Prefab, _poolParent);

        return _pools[config];
    }
}