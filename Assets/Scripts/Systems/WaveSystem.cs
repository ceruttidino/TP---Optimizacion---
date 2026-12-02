using System;
using UnityEngine;

public class WaveSystem : IUpdatable
{
    private const float BurstSpread = 1.2f;  

    private WaveConfig[] waves;
    private IEnemySpawner spawner;
    private PlayArea playArea;
    private float spawnMargin;

    private WaveConfig current;
    private int groupIndex;
    private int spawnedInGroup;
    private int spawnedTotal;
    private int totalToSpawn;
    private float timer;
    private bool running;

    public event Action Cleared;
    public int RemainingToSpawn { get { return running ? totalToSpawn - spawnedTotal : 0; } }
    public WaveConfig Current { get { return current; } } 

    public WaveSystem(WaveConfig[] waves, IEnemySpawner spawner, PlayArea playArea, float spawnMargin)
    {
        this.waves = waves;
        this.spawner = spawner;
        this.playArea = playArea;
        this.spawnMargin = spawnMargin;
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

        if (spawnedTotal < totalToSpawn)
        {
            timer -= deltaTime;
            if (timer <= 0f)
            {
                SpawnBurst();                      
                timer = current.SpawnInterval;
            }
            return;
        }

        if (spawner.AliveCount == 0)
        {
            running = false;
            Cleared?.Invoke();
        }
    }

    private void SpawnBurst()
    {
        Vector2 origin = playArea.RandomPointOutside(spawnMargin);
        int burst = Mathf.Max(1, current.BurstSize);

        for (int i = 0; i < burst && spawnedTotal < totalToSpawn; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * BurstSpread;
            SpawnNext(origin + offset);
        }
    }

    private void SpawnNext(Vector2 position)
    {
        while (spawnedInGroup >= current.Groups[groupIndex].Count)
        {
            groupIndex++;
            spawnedInGroup = 0;
        }

        SpawnGroup group = current.Groups[groupIndex];
        spawner.Spawn(group.Enemy, position);
        spawnedInGroup++;
        spawnedTotal++;
    }
}