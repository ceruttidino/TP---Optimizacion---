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
    public SpriteAnimator Anim = new SpriteAnimator();      
    public float RecycleTime;
    public float StepDust;

    public bool IsAlive { get { return Health > 0f; } }

    public void Reset(EnemyConfig config, Vector2 position)
    {
        Config = config;
        Position = position;
        Health = config.MaxHealth;
        AttackTimer = 0f;
        Radius = config.Prefab.transform.localScale.x * 0.5f;
        KnockbackVelocity = Vector2.zero;
        Target = null;
        StepDust = 0f;
    }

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
    private const float RecycleDelay = 0.5f;

    private const float DustSpacing = 0.75f;

    private Nexus nexus;
    private HealthBars bars;
    private Transform poolParent;
    private IGroundDust dust;
    private List<Enemy> enemies = new List<Enemy>();
    private Dictionary<EnemyConfig, Pool> pools = new Dictionary<EnemyConfig, Pool>();

    private Stack<Enemy> freeEnemies = new Stack<Enemy>();
    private Queue<Enemy> recycling = new Queue<Enemy>();
    private float elapsed;

    public bool IsActive { get; set; }
    public int AliveCount { get { return enemies.Count; } }
    public List<Enemy> Enemies { get { return enemies; } }

    public event Action<Enemy> EnemyKilled;

    public EnemySystem(Nexus nexus, HealthBars bars, Transform poolParent, IGroundDust dust)
    {
        this.nexus = nexus;
        this.bars = bars;
        this.poolParent = poolParent;
        this.dust = dust;
    }

    public void Spawn(EnemyConfig config, Vector2 position)
    {
        if (config == null || config.Prefab == null)
        {
            Debug.LogError("Falta el EnemyConfig o su Prefab. Revisá las waves y los EnemyConfig.", config);
            return;
        }

        Enemy enemy = GetEnemyObject();
        enemy.Reset(config, position);
        enemy.View = GetPool(config).Get(position);
        enemy.Feedback.Attach(enemy.View, bars);
        enemy.Feedback.SetMaxHealth(enemy.Health);

        enemy.Anim.Attach(enemy.View);
        enemy.Anim.Play(config.Animations.Run, config.Animations.FramesPerSecond);

        enemies.Add(enemy);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        elapsed += deltaTime;
        MoveRecycledToFree();

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];

            if (!enemy.IsAlive)
            {
                Kill(i);
                continue;
            }

            ApplyKnockback(enemy, deltaTime);

            bool chasingTroop = enemy.Target != null && enemy.Target.IsAlive;
            Vector2 goal = chasingTroop ? enemy.Target.Position : nexus.Position;
            float range = chasingTroop ? enemy.Config.AttackRange : nexus.Radius + enemy.Radius + 0.05f;

            bool inRange = MoveTo(enemy, goal, range, deltaTime);
            UnitAnimations anims = enemy.Config.Animations;

            if (!inRange)
            {
                enemy.Anim.Play(anims.Run, anims.FramesPerSecond);                  
            }
            else if (ReadyToAttack(enemy, deltaTime))
            {
                if (chasingTroop)
                    enemy.Target.Health -= enemy.Config.Damage;
                else
                    nexus.TakeDamage(enemy.Config.Damage);

                enemy.Anim.PlayOnce(anims.Attack, anims.FramesPerSecond);           
            }
            else if (!enemy.Anim.IsBusy)
            {
                enemy.Anim.Play(anims.Idle, anims.FramesPerSecond);                 
            }

            enemy.Anim.Tick(deltaTime);                                             
            enemy.Feedback.Tick(deltaTime, enemy.Health, enemy.Position, bars);
        }
    }

    private bool MoveTo(Enemy enemy, Vector2 target, float range, float deltaTime)
    {
        Facing.FaceHorizontally(enemy.View.transform, target - enemy.Position);    

        if (Vector2.Distance(enemy.Position, target) <= range)
            return true;

        Vector2 before = enemy.Position;
        enemy.Position = Vector2.MoveTowards(before, target, enemy.Config.Speed * deltaTime);
        enemy.View.transform.position = enemy.Position;
        LeaveDust(enemy, Vector2.Distance(before, enemy.Position));
        return false;
    }

    private void LeaveDust(Enemy enemy, float moved)
    {
        if (dust == null || moved <= 0f)
            return;

        enemy.StepDust += moved;
        if (enemy.StepDust < DustSpacing)
            return;

        enemy.StepDust = 0f;
        dust.Puff(enemy.Position);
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
        Recycle(enemy);
    }

    public void RemoveAll()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            Enemy enemy = enemies[i];
            enemy.Health = 0f;
            enemy.Feedback.Detach(bars);
            GetPool(enemy.Config).Release(enemy.View);
            Recycle(enemy);
        }
        enemies.Clear();
    }

    private Enemy GetEnemyObject()
    {
        if (Pool.PoolingEnabled && freeEnemies.Count > 0)
            return freeEnemies.Pop();

        return new Enemy();
    }

    private void Recycle(Enemy enemy)
    {
        if (!Pool.PoolingEnabled)
            return;

        enemy.RecycleTime = elapsed + RecycleDelay;
        recycling.Enqueue(enemy);
    }

    private void MoveRecycledToFree()
    {
        while (recycling.Count > 0 && recycling.Peek().RecycleTime <= elapsed)
            freeEnemies.Push(recycling.Dequeue());
    }

    private Pool GetPool(EnemyConfig config)
    {
        if (!pools.TryGetValue(config, out Pool pool))
        {
            pool = new Pool(config.Prefab, poolParent);
            pools[config] = pool;
        }
        return pool;
    }
}