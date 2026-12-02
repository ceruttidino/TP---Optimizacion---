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
    public float Radius;
    public Vector2 KnockbackVelocity;
    public Troop Target;
    public UnitFeedback Feedback = new UnitFeedback();

    public bool IsAlive { get { return Health > 0f; } }
    public void Push(Vector2 direction, float force)
    {
        if (direction.sqrMagnitude < 0.0001f)
            return;

        float mass = Mathf.Max(0.2f, Radius * 2f); 
        KnockbackVelocity += direction.normalized * (force / mass);
    }
}

public interface IEnemySpawner
{
    int AliveCount { get; }
    void Spawn(EnemyConfig config, Vector2 position);
}

public class EnemySystem : IUpdatable, IEnemySpawner
{
    private const float KnockbackDamping = 10f;
    private Nexus nexus;
    private HealthBars bars;
    private Transform poolParent;
    private List<Enemy> enemies = new List<Enemy>();
    private Dictionary<EnemyConfig, Pool> pools = new Dictionary<EnemyConfig, Pool>();

    public bool IsActive { get; set; }
    public int AliveCount { get { return enemies.Count; } }
    public List<Enemy> Enemies { get { return enemies; } }

    public event Action<Enemy> EnemyKilled;

    public EnemySystem(Nexus nexus, HealthBars bars, Transform poolParent)
    {
        this.nexus = nexus;
        this.bars = bars;
        this.poolParent = poolParent;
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
        enemy.Feedback.Attach(enemy.View, bars);
        enemy.Feedback.SetMaxHealth(enemy.Health);
        enemy.Radius = config.Prefab.transform.localScale.x * 0.5f;
        enemies.Add(enemy);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];

            if (!enemy.IsAlive)
            {
                Kill(i);
                continue;
            }

            ApplyKnockback(enemy, deltaTime);

            if (enemy.Target != null && enemy.Target.IsAlive)
            {
                if (MoveTo(enemy, enemy.Target.Position, enemy.Config.AttackRange, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    enemy.Target.Health -= enemy.Config.Damage;
            }
            else
            {
                if (MoveTo(enemy, nexus.Position, nexus.Radius + enemy.Radius + 0.05f, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    nexus.TakeDamage(enemy.Config.Damage);
            }

            enemy.Feedback.Tick(deltaTime, enemy.Health, enemy.Position, bars);
        }
    }

    private bool MoveTo(Enemy enemy, Vector2 target, float range, float deltaTime)
    {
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

    private void ApplyKnockback(Enemy enemy, float deltaTime)
    {
        if (enemy.KnockbackVelocity.sqrMagnitude < 0.001f)
        {
            enemy.KnockbackVelocity = Vector2.zero;
            return;
        }

        enemy.Position += enemy.KnockbackVelocity * deltaTime;
        enemy.View.transform.position = enemy.Position;

        enemy.KnockbackVelocity *= Mathf.Exp(-KnockbackDamping * deltaTime);
    }

    private void Kill(int index)
    {
        Enemy enemy = enemies[index];
        enemy.Feedback.Detach(bars);
        GetPool(enemy.Config).Release(enemy.View);
        enemies.RemoveAt(index);
        EnemyKilled?.Invoke(enemy);
    }

    public void RemoveAll()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            enemy.Health = 0f;
            enemy.Feedback.Detach(bars);
            GetPool(enemy.Config).Release(enemy.View);
        }
        enemies.Clear();
    }

    private Pool GetPool(EnemyConfig config)
    {
        if (!pools.ContainsKey(config))
            pools[config] = new Pool(config.Prefab, poolParent);

        return pools[config];
    }
}