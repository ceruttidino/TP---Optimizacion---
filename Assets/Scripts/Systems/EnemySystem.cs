using System;
using System.Collections.Generic;
using UnityEngine;

public class Enemy
{
    public EnemyConfig Config;
    public GameObject View;
    public Vector2 Position;
    public float Health;
    public float AttackTimer;
    public Troop Target;
    public UnitFeedback Feedback = new UnitFeedback();

    public bool IsAlive { get { return Health > 0f; } }
}

public interface IEnemySpawner
{
    int AliveCount { get; }
    void Spawn(EnemyConfig config, Vector2 position);
}

public class EnemySystem : IUpdatable, IEnemySpawner
{
    private Nexus _nexus;
    private HealthBars _bars;
    private Transform _poolParent;
    private List<Enemy> _enemies = new List<Enemy>();
    private Dictionary<EnemyConfig, Pool> _pools = new Dictionary<EnemyConfig, Pool>();

    public bool IsActive { get; set; }
    public int AliveCount { get { return _enemies.Count; } }
    public List<Enemy> Enemies { get { return _enemies; } }

    public event Action<Enemy> EnemyKilled;

    public EnemySystem(Nexus nexus, HealthBars bars, Transform poolParent)
    {
        _nexus = nexus;
        _bars = bars;
        _poolParent = poolParent;
    }

    public void Spawn(EnemyConfig config, Vector2 position)
    {
        if (config == null || config.Prefab == null)
        {
            Debug.LogError("Falta el EnemyConfig o su Prefab. Revisá las waves y los EnemyConfig.", config);
            return;
        }

        Enemy enemy = new Enemy();
        enemy.Config = config;
        enemy.Position = position;
        enemy.Health = config.MaxHealth;
        enemy.View = GetPool(config).Get(position);
        enemy.Feedback.Attach(enemy.View, _bars);
        enemy.Feedback.SetMaxHealth(enemy.Health);
        _enemies.Add(enemy);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _enemies[i];

            if (!enemy.IsAlive)
            {
                Kill(i);
                continue;
            }

            if (enemy.Target != null && enemy.Target.IsAlive)
            {
                if (MoveTo(enemy, enemy.Target.Position, enemy.Config.AttackRange, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    enemy.Target.Health -= enemy.Config.Damage;
            }
            else
            {
                if (MoveTo(enemy, _nexus.Position, _nexus.Radius, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    _nexus.TakeDamage(enemy.Config.Damage);
            }

            enemy.Feedback.Tick(deltaTime, enemy.Health, enemy.Position, _bars);
        }
    }

    private bool MoveTo(Enemy enemy, Vector2 target, float range, float deltaTime)
    {
        // NUEVO: mirar hacia donde va (o hacia lo que está atacando)
        Facing.Rotate(enemy.View.transform, target - enemy.Position);

        if (Vector2.Distance(enemy.Position, target) <= range)
            return true;

        enemy.Position = Vector2.MoveTowards(enemy.Position, target, enemy.Config.Speed * deltaTime);
        enemy.View.transform.position = enemy.Position;
        return false;
    }

    private bool ReadyToAttack(Enemy enemy, float deltaTime)
    {
        enemy.AttackTimer -= deltaTime;
        if (enemy.AttackTimer > 0f)
            return false;

        enemy.AttackTimer = enemy.Config.AttackCooldown;
        return true;
    }

    private void Kill(int index)
    {
        Enemy enemy = _enemies[index];
        enemy.Feedback.Detach(_bars);
        GetPool(enemy.Config).Release(enemy.View);
        _enemies.RemoveAt(index);
        EnemyKilled?.Invoke(enemy);
    }

    public void RemoveAll()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = _enemies[i];
            enemy.Health = 0f;
            enemy.Feedback.Detach(_bars);
            GetPool(enemy.Config).Release(enemy.View);
        }
        _enemies.Clear();
    }

    private Pool GetPool(EnemyConfig config)
    {
        if (!_pools.ContainsKey(config))
            _pools[config] = new Pool(config.Prefab, _poolParent);

        return _pools[config];
    }
}