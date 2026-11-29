using System;
using UnityEngine;

public class Nexus
{
    public Vector2 Position { get; private set; }
    public float Radius { get; private set; }
    public float MaxHealth { get; private set; }
    public float Health { get; private set; }

    public event Action Damaged;    // NUEVO: cada vez que recibe un golpe
    public event Action Destroyed;

    public Nexus(Vector2 position, float radius, float maxHealth)
    {
        Position = position;
        Radius = radius;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (Health <= 0f)
            return;

        Health -= amount;
        Damaged?.Invoke();          // NUEVO

        if (Health <= 0f)
        {
            Health = 0f;
            Destroyed?.Invoke();
        }
    }

    public void Repair()
    {
        Health = MaxHealth;
    }
}