using System;
using UnityEngine;

public class WaveSystem : IUpdatable
{
    private WaveConfig[] waves;
    private IEnemySpawner spawner;
    private Vector2 center;
    private float spawnRadius;

    private WaveConfig current;
    private int spawnedCount;
    private float timer;
    private bool running;

    public event Action Cleared;

    public int RemainingToSpawn { get { return running ? current.Enemies.Length - spawnedCount : 0; } }

    public WaveSystem(WaveConfig[] waves, IEnemySpawner spawner, Vector2 center, float spawnRadius)
    {
        this.waves = waves;
        this.spawner = spawner;
        this.center = center;
        this.spawnRadius = spawnRadius;
    }

    public void StartWave(int index)
    {
        current = waves[index];
        spawnedCount = 0;
        timer = 0f;
        running = true;
    }

    public void Stop()
    {
        running = false;
    }

    public void Tick(float deltaTime)
    {
        if (!running)
            return;

        // Todavía quedan enemigos por salir
        if (spawnedCount < current.Enemies.Length)
        {
            timer -= deltaTime;
            if (timer <= 0f)
            {
                spawner.Spawn(current.Enemies[spawnedCount], RandomSpawnPoint());
                spawnedCount++;
                timer = current.SpawnInterval;
            }
            return;
        }

        // Ya salieron todos: la wave termina cuando no queda ninguno vivo
        if (spawner.AliveCount == 0)
        {
            running = false;
            Cleared?.Invoke();
        }
    }

    private Vector2 RandomSpawnPoint()
    {
        float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        return center + direction * spawnRadius;
    }
}
