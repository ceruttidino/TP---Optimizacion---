using System;
using System.Collections.Generic;
using UnityEngine;

public class Projectile
{
    public GameObject View;
    public Pool Pool;
    public Vector2 Position;
    public Enemy Target;
    public float Damage;
    public float Speed;
    public float ExplosionRadius;
}

public class ProjectileSystem : IUpdatable
{
    private const float KnockbackPerDamage = 0.5f;

    private Transform poolParent;
    private List<Enemy> enemies;
    private List<Projectile> projectiles = new List<Projectile>();
    private Dictionary<GameObject, Pool> pools = new Dictionary<GameObject, Pool>();
    private Stack<Projectile> freeProjectiles = new Stack<Projectile>();   

    public bool IsActive { get; set; }
    public event Action<Vector2, float> Hit;
    public event Action<Vector2, float> Exploded;
    public event Action<bool> Fired;                                       

    public ProjectileSystem(Transform poolParent, List<Enemy> enemies)
    {
        this.poolParent = poolParent;
        this.enemies = enemies;
    }

    public void Fire(GameObject prefab, Vector2 from, Enemy target, float damage, float speed, float explosionRadius)
    {
        Projectile projectile = (Pool.PoolingEnabled && freeProjectiles.Count > 0) ? freeProjectiles.Pop() : new Projectile();

        projectile.Pool = GetPool(prefab);
        projectile.View = projectile.Pool.Get(from);

        if (projectile.View.TryGetComponent(out TrailRenderer trail))
            trail.Clear();

        projectile.Position = from;
        projectile.Target = target;
        projectile.Damage = damage;
        projectile.Speed = speed;
        projectile.ExplosionRadius = explosionRadius;
        projectiles.Add(projectile);
        Fired?.Invoke(explosionRadius > 0f);                              
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            Projectile projectile = projectiles[i];

            if (!projectile.Target.IsAlive)
            {
                Remove(i);
                continue;
            }

            Vector2 direction = projectile.Target.Position - projectile.Position;
            Facing.Rotate(projectile.View.transform, direction);

            projectile.Position = Vector2.MoveTowards(projectile.Position, projectile.Target.Position, projectile.Speed * deltaTime);
            projectile.View.transform.position = projectile.Position;

            if (Vector2.Distance(projectile.Position, projectile.Target.Position) < 0.1f)
            {
                if (projectile.ExplosionRadius > 0f)
                {
                    Explode(projectile);
                }
                else
                {
                    projectile.Target.Health -= projectile.Damage;
                    projectile.Target.Push(direction, projectile.Damage * KnockbackPerDamage);
                    Hit?.Invoke(projectile.Position, projectile.Damage);
                }

                Remove(i);
            }
        }
    }

    private void Explode(Projectile projectile)
    {
        float sqrRadius = projectile.ExplosionRadius * projectile.ExplosionRadius;

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            if (!enemy.IsAlive)
                continue;

            Vector2 fromCenter = enemy.Position - projectile.Position;
            if (fromCenter.sqrMagnitude > sqrRadius)
                continue;

            enemy.Health -= projectile.Damage;
            enemy.Push(fromCenter, projectile.Damage * KnockbackPerDamage);
            Hit?.Invoke(enemy.Position, projectile.Damage);
        }

        Exploded?.Invoke(projectile.Position, projectile.ExplosionRadius);
    }

    public void RemoveAll()
    {
        for (int i = projectiles.Count - 1; i >= 0; i--)
            Remove(i);
    }

    private void Remove(int index)
    {
        Projectile projectile = projectiles[index];
        projectile.Pool.Release(projectile.View);
        projectiles.RemoveAt(index);

        projectile.Target = null;
        projectile.View = null;
        if (Pool.PoolingEnabled)
            freeProjectiles.Push(projectile);
    }

    private Pool GetPool(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out Pool pool))
        {
            pool = new Pool(prefab, poolParent);
            pools[prefab] = pool;
        }
        return pool;
    }
}