using System;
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
    public float Radius;
    public Enemy Target;
    public UnitFeedback Feedback = new UnitFeedback();
    public SpriteAnimator Anim = new SpriteAnimator();
    public float StepDust;

    public bool IsAlive { get { return Health > 0f; } }
}

public class TroopSystem : IUpdatable
{
    private const float DustSpacing = 0.75f;

    private Inventory inventory;
    private TroopUpgrades upgrades;
    private ProjectileSystem projectiles;
    private HealthBars bars;
    private Transform poolParent;
    private IGroundDust dust;
    private List<Troop> troops = new List<Troop>();
    private Dictionary<TroopConfig, Pool> pools = new Dictionary<TroopConfig, Pool>();
    private Stack<Troop> freeTroops = new Stack<Troop>();

    public bool IsActive { get; set; }

    public event Action<Vector2, float> MeleeHit;
    public List<Troop> Troops { get { return troops; } }

    public TroopSystem(Inventory inventory, TroopUpgrades upgrades, ProjectileSystem projectiles, HealthBars bars, Transform poolParent, IGroundDust dust)
    {
        this.inventory = inventory;
        this.upgrades = upgrades;
        this.projectiles = projectiles;
        this.bars = bars;
        this.poolParent = poolParent;
        this.dust = dust;
    }

    public bool Place(TroopConfig config, Vector2 position)
    {
        if (!inventory.TryTake(config))
            return false;

        Troop troop = GetTroop();
        troop.Config = config;
        troop.Position = position;
        troop.View = GetPool(config).Get(position);
        troop.Feedback.Attach(troop.View, bars);
        ApplyStats(troop);
        troop.Radius = config.Prefab.transform.localScale.x * 0.5f;
        troop.StepDust = 0f;

        troop.Anim.Attach(troop.View);
        troop.Anim.Play(config.Animations.Idle, config.Animations.FramesPerSecond);

        troops.Add(troop);
        return true;
    }

    public void PrepareForCombat()
    {
        for (int i = 0; i < troops.Count; i++)
            ApplyStats(troops[i]);
    }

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

            troop.Feedback.Tick(deltaTime, troop.Health, troop.Position, bars);
            UpdateBehaviour(troop, deltaTime);              
            troop.Anim.Tick(deltaTime);                     
        }
    }

    private void UpdateBehaviour(Troop troop, float deltaTime)
    {
        UnitAnimations anims = troop.Config.Animations;

        // Sin objetivo: quieta
        if (troop.Target == null || !troop.Target.IsAlive)
        {
            PlayIdle(troop);
            return;
        }

        Facing.FaceHorizontally(troop.View.transform, troop.Target.Position - troop.Position); 

        if (Vector2.Distance(troop.Position, troop.Target.Position) > troop.Config.AttackRange)
        {
            Vector2 before = troop.Position;
            troop.Position = Vector2.MoveTowards(before, troop.Target.Position, troop.Config.Speed * deltaTime);
            troop.View.transform.position = troop.Position;
            LeaveDust(troop, Vector2.Distance(before, troop.Position));
            troop.Anim.Play(anims.Run, anims.FramesPerSecond);
            return;
        }

        troop.AttackTimer -= deltaTime;
        if (troop.AttackTimer > 0f)
        {
            PlayIdle(troop);
            return;
        }

        troop.AttackTimer = troop.Config.AttackCooldown;
        Attack(troop);
        troop.Anim.PlayOnce(anims.Attack, anims.FramesPerSecond);
    }

    private void LeaveDust(Troop troop, float moved)
    {
        if (dust == null || moved <= 0f)
            return;

        troop.StepDust += moved;
        if (troop.StepDust < DustSpacing)
            return;

        troop.StepDust = 0f;
        dust.Puff(troop.Position);
    }

    private void PlayIdle(Troop troop)
    {
        if (!troop.Anim.IsBusy)
            troop.Anim.Play(troop.Config.Animations.Idle, troop.Config.Animations.FramesPerSecond);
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
        Troop troop = troops[index];
        troop.Feedback.Detach(bars);
        GetPool(troop.Config).Release(troop.View);
        inventory.Add(troop.Config, 1);
        troops.RemoveAt(index);
        ReleaseTroop(troop);
    }

    public void ReturnAllToInventory()
    {
        for (int i = 0; i < troops.Count; i++)
        {
            Troop troop = troops[i];
            troop.Health = 0f;
            troop.Feedback.Detach(bars);
            GetPool(troop.Config).Release(troop.View);
            inventory.Add(troop.Config, 1);
            ReleaseTroop(troop);
        }
        troops.Clear();
    }

    private Troop GetTroop()
    {
        if (Pool.PoolingEnabled && freeTroops.Count > 0)
            return freeTroops.Pop();

        return new Troop();
    }

    private void ReleaseTroop(Troop troop)
    {
        troop.Target = null;
        troop.View = null;
        if (Pool.PoolingEnabled)
            freeTroops.Push(troop);
    }

    private Pool GetPool(TroopConfig config)
    {
        if (!pools.TryGetValue(config, out Pool pool))
        {
            pool = new Pool(config.Prefab, poolParent);
            pools[config] = pool;
        }
        return pool;
    }
}