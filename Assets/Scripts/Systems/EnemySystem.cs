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

// Lo único que el WaveSystem necesita saber de los enemigos
public interface IEnemySpawner
{
    int AliveCount { get; }
    void Spawn(EnemyConfig config, Vector2 position);
}

public class EnemySystem : IUpdatable, IEnemySpawner
{
    private Nexus nexus;
    private HealthBars bars;
    private Transform poolParent;
    private List<Enemy> enemies = new List<Enemy>();
    private Dictionary<EnemyConfig, Pool> pools = new Dictionary<EnemyConfig, Pool>();

    public bool IsActive { get; set; }
    public int AliveCount { get { return enemies.Count; } }
    public List<Enemy> Enemies { get { return enemies; } }

    public event Action<EnemyConfig> EnemyKilled;

    public EnemySystem(Nexus nexus, HealthBars bars, Transform poolParent)
    {
        this.nexus = nexus;
        this.bars = bars;
        this.poolParent = poolParent;
    }

    public void Spawn(EnemyConfig config, Vector2 position)
    {
        Enemy enemy = new Enemy();
        enemy.Config = config;
        enemy.Position = position;
        enemy.Health = config.MaxHealth;
        enemy.View = GetPool(config).Get(position);
        enemy.Feedback.Attach(enemy.View, bars);
        enemy.Feedback.SetMaxHealth(enemy.Health);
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

            if (enemy.Target != null && enemy.Target.IsAlive)
            {
                // Persigue y ataca a una tropa
                if (MoveTo(enemy, enemy.Target.Position, enemy.Config.AttackRange, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    enemy.Target.Health -= enemy.Config.Damage;
            }
            else
            {
                // Va al nexo y lo ataca
                if (MoveTo(enemy, nexus.Position, nexus.Radius, deltaTime) && ReadyToAttack(enemy, deltaTime))
                    nexus.TakeDamage(enemy.Config.Damage);
            }

            // flash si recibió daño + actualizar su barra
            enemy.Feedback.Tick(deltaTime, enemy.Health, enemy.Position, bars);
        }
    }

    // Camina hacia un punto. Devuelve true si ya está lo bastante cerca para atacar.
    private bool MoveTo(Enemy enemy, Vector2 target, float range, float deltaTime)
    {
        if (Vector2.Distance(enemy.Position, target) <= range)
            return true;

        enemy.Position = Vector2.MoveTowards(enemy.Position, target, enemy.Config.Speed * deltaTime);
        enemy.View.transform.position = enemy.Position;
        return false;
    }

    // Cuenta el cooldown. Devuelve true cuando puede pegar.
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
        Enemy enemy = enemies[index];
        enemy.Feedback.Detach(bars);
        GetPool(enemy.Config).Release(enemy.View);
        enemies.RemoveAt(index);
        EnemyKilled?.Invoke(enemy.Config);
    }

    public void RemoveAll()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            enemy.Health = 0f; // así nadie sigue apuntándole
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
