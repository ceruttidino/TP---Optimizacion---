using System.Collections.Generic;
using UnityEngine;
using System;

public class Projectile
{
    public GameObject View;
    public Pool Pool;
    public Vector2 Position;
    public Enemy Target;
    public float Damage;
    public float Speed;
}

public class ProjectileSystem : IUpdatable
{
    private Transform _poolParent;
    private List<Projectile> _projectiles = new List<Projectile>();
    private Dictionary<GameObject, Pool> _pools = new Dictionary<GameObject, Pool>();

    public bool IsActive { get; set; }

    public event Action<Vector2> Hit;

    public ProjectileSystem(Transform poolParent)
    {
        _poolParent = poolParent;
    }

    public void Fire(GameObject prefab, Vector2 from, Enemy target, float damage, float speed)
    {
        Projectile projectile = new Projectile();
        projectile.Pool = GetPool(prefab);
        projectile.View = projectile.Pool.Get(from);

        TrailRenderer trail = projectile.View.GetComponent<TrailRenderer>();
        if (trail != null)
            trail.Clear();

        projectile.Position = from;
        projectile.Target = target;
        projectile.Damage = damage;
        projectile.Speed = speed;
        _projectiles.Add(projectile);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            Projectile projectile = _projectiles[i];

            if (!projectile.Target.IsAlive)
            {
                Remove(i);
                continue;
            }

            // NUEVO: la bala apunta hacia el enemigo
            Facing.Rotate(projectile.View.transform, projectile.Target.Position - projectile.Position);

            projectile.Position = Vector2.MoveTowards(projectile.Position, projectile.Target.Position, projectile.Speed * deltaTime);
            projectile.View.transform.position = projectile.Position;

            if (Vector2.Distance(projectile.Position, projectile.Target.Position) < 0.1f)
            {
                projectile.Target.Health -= projectile.Damage;
                Hit?.Invoke(projectile.Position);              
                Remove(i);
            }
        }
    }

    public void RemoveAll()
    {
        for (int i = _projectiles.Count - 1; i >= 0; i--)
            Remove(i);
    }

    private void Remove(int index)
    {
        Projectile projectile = _projectiles[index];
        projectile.Pool.Release(projectile.View);
        _projectiles.RemoveAt(index);
    }

    private Pool GetPool(GameObject prefab)
    {
        if (!_pools.ContainsKey(prefab))
            _pools[prefab] = new Pool(prefab, _poolParent);

        return _pools[prefab];
    }
}