using System;
using UnityEngine;

// se spawnean por grupo de enemigos
public class WaveSystem : IUpdatable
{
    private WaveConfig[] waves;
    private IEnemySpawner spawner;
    private Vector2 center;
    private float spawnRadius;

    private WaveConfig current;
    private int groupIndex; // en qué grupo vamos
    private int spawnedInGroup; // cuántos salieron de ese grupo
    private int spawnedTotal; // cuántos salieron en toda la wave
    private int totalToSpawn;
    private float timer;
    private bool running;

    public event Action Cleared;
    public int RemainingToSpawn { get { return running ? totalToSpawn - spawnedTotal : 0; } }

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
        groupIndex = 0;
        spawnedInGroup = 0;
        spawnedTotal = 0;
        totalToSpawn = current.TotalEnemies();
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
        if (spawnedTotal < totalToSpawn)
        {
            timer -= deltaTime;
            if (timer <= 0f)
            {
                SpawnNext();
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

    private void SpawnNext()
    {
        // Si el grupo actual ya terminó, pasar al siguiente
        while (spawnedInGroup >= current.Groups[groupIndex].Count)
        {
            groupIndex++;
            spawnedInGroup = 0;
        }

        SpawnGroup group = current.Groups[groupIndex];
        spawner.Spawn(group.Enemy, RandomSpawnPoint());
        spawnedInGroup++;
        spawnedTotal++;
    }


    private Vector2 RandomSpawnPoint()
    {
        float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        return center + direction * spawnRadius;
    }
}
