using System;
using System.Collections.Generic;
using UnityEngine;

public class CustomUpdateManager
{
    private List<IUpdatable> fast = new List<IUpdatable>();
    private List<IUpdatable> slow = new List<IUpdatable>();

    private float slowInterval;
    private float slowTimer;
    private float hitStopTimer;                 

    public bool IsPaused { get; private set; }
    public float TimeScale { get; set; } = 1f;

    public event Action<bool> PausedChanged;

    public CustomUpdateManager(float slowInterval)
    {
        this.slowInterval = slowInterval;
    }

    public void AddFast(IUpdatable system)
    {
        if (system == null)
        {
            Debug.LogError("Se intentó registrar un sistema NULL en AddFast. ¿Lo creaste antes de registrarlo?");
            return;
        }
        fast.Add(system);
    }

    public void AddSlow(IUpdatable system)
    {
        if (system == null)
        {
            Debug.LogError("Se intentó registrar un sistema NULL en AddSlow. ¿Lo creaste antes de registrarlo?");
            return;
        }
        slow.Add(system);
    }

    public void Remove(IUpdatable system)
    {
        fast.Remove(system);
        slow.Remove(system);
    }

    public void Pause()
    {
        IsPaused = true;
        PausedChanged?.Invoke(true);
    }

    public void Resume()
    {
        IsPaused = false;
        PausedChanged?.Invoke(false);
    }

    public void HitStop(float duration)
    {
        if (duration > hitStopTimer)
            hitStopTimer = duration;
    }

    public void Tick(float deltaTime)
    {
        if (IsPaused)
            return;

        if (hitStopTimer > 0f)
        {
            hitStopTimer -= deltaTime;
            return;
        }

        float scaledDelta = deltaTime * TimeScale;

        for (int i = 0; i < fast.Count; i++)
            fast[i].Tick(scaledDelta);

        slowTimer += scaledDelta;
        if (slowTimer >= slowInterval)
        {
            for (int i = 0; i < slow.Count; i++)
                slow[i].Tick(slowTimer);

            slowTimer = 0f;
        }
    }
}