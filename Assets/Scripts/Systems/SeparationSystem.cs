using System.Collections.Generic;
using UnityEngine;

public class SeparationSystem : IUpdatable
{
    private const float PushStrength = 8f;

    private List<Enemy> enemies;

    public SeparationSystem(List<Enemy> enemies)
    {
        this.enemies = enemies;
    }

    public void Tick(float deltaTime)
    {
        int count = enemies.Count;

        for (int i = 0; i < count; i++)
        {
            Enemy a = enemies[i];
            Vector2 push = Vector2.zero;

            for (int j = 0; j < count; j++)
            {
                if (i == j)
                    continue;

                Enemy b = enemies[j];
                Vector2 difference = a.Position - b.Position;
                float minDistance = a.Radius + b.Radius;
                float sqrDistance = difference.sqrMagnitude;

                if (sqrDistance > 0.0001f && sqrDistance < minDistance * minDistance)
                {
                    float distance = Mathf.Sqrt(sqrDistance);
                    push += difference / distance * (minDistance - distance);
                }
            }

            if (push.sqrMagnitude > 0f)
            {
                a.Position += push * PushStrength * deltaTime;
                a.View.transform.position = a.Position;
            }
        }
    }
}