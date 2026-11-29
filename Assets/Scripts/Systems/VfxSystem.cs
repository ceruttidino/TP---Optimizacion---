using System.Collections.Generic;
using UnityEngine;

// NUEVO: efectos de partículas con pool (explosiones, impactos)
public class VfxSystem : IUpdatable
{
    // Un efecto que se está reproduciendo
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
    private Stack<ActiveEffect> freeEntries = new Stack<ActiveEffect>(); // también reciclamos estos objetos: cero basura para el GC

    public VfxSystem(Transform poolParent, CustomUpdateManager updateManager)
    {
        this.poolParent = poolParent;
        this.updateManager = updateManager;
        updateManager.PausedChanged += OnPausedChanged;
    }

    public void Play(ParticleSystem prefab, Vector2 position)
    {
        if (prefab == null)
            return; // sin efecto asignado: no hace nada

        Pool pool = GetPool(prefab.gameObject);
        GameObject obj = pool.Get(position);
        ParticleSystem particles = obj.GetComponent<ParticleSystem>();

        // Las partículas van a la misma velocidad que el juego (x1 / x2)
        ParticleSystem.MainModule main = particles.main;
        main.simulationSpeed = updateManager.TimeScale;

        particles.Clear(true);
        particles.Play(true);

        ActiveEffect effect = freeEntries.Count > 0 ? freeEntries.Pop() : new ActiveEffect();
        effect.Particles = particles;
        effect.Pool = pool;
        effect.TimeLeft = main.duration + main.startLifetime.constantMax; // cuánto tarda en terminar del todo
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

            // Terminó: vuelve al pool
            effect.Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effect.Pool.Release(effect.Particles.gameObject);
            effect.Particles = null;
            effect.Pool = null;
            freeEntries.Push(effect);
            active.RemoveAt(i);
        }
    }

    // Las partículas usan el reloj de Unity, no el nuestro: hay que pausarlas a mano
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