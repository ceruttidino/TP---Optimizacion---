using System.Collections.Generic;
using UnityEngine;

public class VfxSystem : IUpdatable
{
    private const int MaxActive = 12;

    private class ActiveEffect
    {
        public ParticleSystem Particles;
        public Pool Pool;
        public float TimeLeft;
    }

    private Transform poolParent;
    private CustomUpdateManager updateManager;
    private Dictionary<GameObject, Pool> pools = new Dictionary<GameObject, Pool>();
    private List<ActiveEffect> active = new List<ActiveEffect>();
    private Stack<ActiveEffect> freeEntries = new Stack<ActiveEffect>();

    public VfxSystem(Transform poolParent, CustomUpdateManager updateManager)
    {
        this.poolParent = poolParent;
        this.updateManager = updateManager;
        updateManager.PausedChanged += OnPausedChanged;
    }

    public void Play(ParticleSystem prefab, Vector2 position)
    {
        if (prefab == null)
            return;

        while (active.Count >= MaxActive)
            ReleaseAt(0);

        Pool pool = GetPool(prefab.gameObject);
        GameObject obj = pool.Get(position);
        ParticleSystem particles = obj.GetComponent<ParticleSystem>();

        ParticleSystem.MainModule main = particles.main;
        main.simulationSpeed = updateManager.TimeScale;

        particles.Clear(true);
        particles.Play(true);

        ActiveEffect effect = freeEntries.Count > 0 ? freeEntries.Pop() : new ActiveEffect();
        effect.Particles = particles;
        effect.Pool = pool;
        effect.TimeLeft = main.duration + main.startLifetime.constantMax;
        active.Add(effect);
    }

    public void Tick(float deltaTime)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            ActiveEffect effect = active[i];
            effect.TimeLeft -= deltaTime;
            if (effect.TimeLeft > 0f)
                continue;

            ReleaseAt(i);
        }
    }

    private void ReleaseAt(int index)
    {
        ActiveEffect effect = active[index];
        effect.Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        effect.Pool.Release(effect.Particles.gameObject);
        effect.Particles = null;
        effect.Pool = null;
        freeEntries.Push(effect);
        active.RemoveAt(index);
    }

    private void OnPausedChanged(bool paused)
    {
        for (int i = 0; i < active.Count; i++)
        {
            if (paused)
                active[i].Particles.Pause(true);
            else
                active[i].Particles.Play(true);
        }
    }

    private Pool GetPool(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Pool(prefab, poolParent);

        return pools[prefab];
    }
}
