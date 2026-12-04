using System.Collections.Generic;
using UnityEngine;

public class TargetingSystem : IUpdatable
{
    private List<Troop> troops;
    private List<Enemy> enemies;
    private Camera camera;

    public TargetingSystem(List<Troop> troops, List<Enemy> enemies, Camera camera)
    {
        this.troops = troops;
        this.enemies = enemies;
        this.camera = camera;
    }

    public void Tick(float deltaTime)
    {
        Rect visibleArea = GetVisibleArea();

        for (int i = 0; i < troops.Count; i++)
            troops[i].Target = FindClosestEnemy(troops[i].Position, visibleArea);

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            if (enemy.Target != null && enemy.Target.IsAlive)
                continue;

            enemy.Target = FindClosestTroop(enemy.Position, enemy.Config.PersueRange);
        }
    }

    private Enemy FindClosestEnemy(Vector2 position, Rect visibleArea)
    {
        Enemy closest = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            if (!enemy.IsAlive)
                continue;

            if (!visibleArea.Contains(enemy.Position))
                continue;

            float distance = (enemy.Position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy;
            }
        }
        return closest;
    }

    private Rect GetVisibleArea()
    {
        float height = camera.orthographicSize * 2f;
        float width = height * camera.aspect;
        Vector2 center = camera.transform.position;

        return new Rect(center.x - width / 2f, center.y - height / 2f, width, height);
    }

    private Troop FindClosestTroop(Vector2 position, float maxRange)
    {
        Troop closest = null;
        float closestDistance = maxRange * maxRange;

        for (int i = 0; i < troops.Count; i++)
        {
            Troop troop = troops[i];
            if (!troop.IsAlive)
                continue;

            float distance = (troop.Position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = troop;
            }
        }
        return closest;
    }
}
