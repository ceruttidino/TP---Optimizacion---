using System.Collections.Generic;
using UnityEngine;

public class NexusObstacleSystem : IUpdatable
{
    private Nexus nexus;
    private List<Enemy> enemies;
    private List<Troop> troops;

    public NexusObstacleSystem(Nexus nexus, List<Enemy> enemies, List<Troop> troops)
    {
        this.nexus = nexus;
        this.enemies = enemies;
        this.troops = troops;
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy enemy = enemies[i];
            Vector2 corrected;
            if (PushOut(enemy.Position, enemy.Radius, out corrected))
            {
                enemy.Position = corrected;
                enemy.View.transform.position = corrected;
            }
        }

        for (int i = 0; i < troops.Count; i++)
        {
            Troop troop = troops[i];
            Vector2 corrected;
            if (PushOut(troop.Position, troop.Radius, out corrected))
            {
                troop.Position = corrected;
                troop.View.transform.position = corrected;
            }
        }
    }

    private bool PushOut(Vector2 position, float unitRadius, out Vector2 result)
    {
        Vector2 fromCenter = position - nexus.Position;
        float minDistance = nexus.Radius + unitRadius;   

        if (fromCenter.sqrMagnitude >= minDistance * minDistance)
        {
            result = position; 
            return false;
        }

        float distance = fromCenter.magnitude;
        Vector2 direction = distance > 0.0001f ? fromCenter / distance : Vector2.up;

        result = nexus.Position + direction * minDistance;
        return true;
    }
}