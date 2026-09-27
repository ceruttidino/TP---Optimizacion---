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
}

public class ProjectileSystem : IUpdatable
{
    private Transform poolParent;
    private List<Projectile> projectiles = new List<Projectile>();
    private Dictionary<GameObject, Pool> pools = new Dictionary<GameObject, Pool>();

    public bool IsActive { get; set; }

    public ProjectileSystem(Transform poolParent)
    {
        this.poolParent = poolParent;
    }

    public void Fire(GameObject prefab, Vector2 from, Enemy target, float damage, float speed)
    {
        Projectile projectile = new Projectile();
        projectile.Pool = GetPool(prefab);
        projectile.View = projectile.Pool.Get(from);
        projectile.Position = from;
        projectile.Target = target;
        projectile.Damage = damage;
        projectile.Speed = speed;
        projectiles.Add(projectile);
    }

    public void Tick(float deltaTime)
    {
        if (!IsActive)
            return;

        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            Projectile projectile = projectiles[i];

            // El enemigo murió antes de que llegue: la bala desaparece
            if (!projectile.Target.IsAlive)
            {
                Remove(i);
                continue;
            }

            // Perseguir al objetivo
            projectile.Position = Vector2.MoveTowards(projectile.Position, projectile.Target.Position, projectile.Speed * deltaTime);
            projectile.View.transform.position = projectile.Position;

            // Llegó: hace daño y desaparece
            if (Vector2.Distance(projectile.Position, projectile.Target.Position) < 0.1f)
            {
                projectile.Target.Health -= projectile.Damage;
                Remove(i);
            }
        }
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
    }

    private Pool GetPool(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Pool(prefab, poolParent);

        return pools[prefab];
    }
}
