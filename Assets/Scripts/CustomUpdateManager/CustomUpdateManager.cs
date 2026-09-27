using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CustomUpdateManager
{
    private List<IUpdatable> fast = new List<IUpdatable>(); // corren cada frame
    private List<IUpdatable> slow = new List<IUpdatable>(); // corren cada tanto

    private float slowInterval;
    private float slowTimer;

    public bool IsPaused { get; private set; }

    public CustomUpdateManager(float slowInterval)
    {
        this.slowInterval = slowInterval;
    }

    // El orden en que los agregás es el orden en que se ejecutan.
    public void AddFast(IUpdatable system) { fast.Add(system); }
    public void AddSlow(IUpdatable system) { slow.Add(system); }

    public void Remove(IUpdatable system)
    {
        fast.Remove(system);
        slow.Remove(system);
    }

    public void Pause() { IsPaused = true; }
    public void Resume() { IsPaused = false; }

    public void Tick(float deltaTime)
    {
        if (IsPaused)
            return;

        for (int i = 0; i < fast.Count; i++)
            fast[i].Tick(deltaTime);

        slowTimer += deltaTime;
        if (slowTimer >= slowInterval)
        {
            for (int i = 0; i < slow.Count; i++)
                slow[i].Tick(slowTimer);

            slowTimer = 0f;
        }
    }
}
