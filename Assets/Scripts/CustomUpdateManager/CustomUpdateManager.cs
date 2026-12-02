using System;
using System.Collections.Generic;
using Unity.Profiling;                                                    
using UnityEngine;

public class CustomUpdateManager
{
    private List<IUpdatable> fast = new List<IUpdatable>();
    private List<IUpdatable> slow = new List<IUpdatable>();

    private List<ProfilerMarker> fastMarkers = new List<ProfilerMarker>();
    private List<ProfilerMarker> slowMarkers = new List<ProfilerMarker>();

    private static readonly ProfilerMarker fastGroupMarker = new ProfilerMarker("UpdateManager.Fast");
    private static readonly ProfilerMarker slowGroupMarker = new ProfilerMarker("UpdateManager.Slow");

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
            Debug.LogError("CustomUpdateManager: se intentó registrar un sistema rápido null.");
            return;
        }
        fast.Add(system);
        fastMarkers.Add(new ProfilerMarker(system.GetType().Name));    
    }

    public void AddSlow(IUpdatable system)
    {
        if (system == null)
        {
            Debug.LogError("CustomUpdateManager: se intentó registrar un sistema lento null.");
            return;
        }
        slow.Add(system);
        slowMarkers.Add(new ProfilerMarker(system.GetType().Name));     
    }

    public void Remove(IUpdatable system)
    {
        int i = fast.IndexOf(system);
        if (i >= 0)
        {
            fast.RemoveAt(i);
            fastMarkers.RemoveAt(i);
        }

        i = slow.IndexOf(system);
        if (i >= 0)
        {
            slow.RemoveAt(i);
            slowMarkers.RemoveAt(i);
        }
    }

    public void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;
        PausedChanged?.Invoke(true);
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        PausedChanged?.Invoke(false);
    }

    public void HitStop(float duration)
    {
        hitStopTimer = Mathf.Max(hitStopTimer, duration);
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

        fastGroupMarker.Begin();
        for (int i = 0; i < fast.Count; i++)
        {
            fastMarkers[i].Begin();
            fast[i].Tick(scaledDelta);
            fastMarkers[i].End();
        }
        fastGroupMarker.End();

        slowTimer += scaledDelta;
        if (slowTimer >= slowInterval)
        {
            float slowDelta = slowTimer;
            slowTimer = 0f;

            slowGroupMarker.Begin();                                    
            for (int i = 0; i < slow.Count; i++)
            {
                slowMarkers[i].Begin();                                
                slow[i].Tick(slowDelta);
                slowMarkers[i].End();                                
            }
            slowGroupMarker.End();                                
        }
    }
}