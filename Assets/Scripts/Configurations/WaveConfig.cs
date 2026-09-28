using System;
using UnityEngine;

[Serializable]
public class SpawnGroup
{
    public EnemyConfig Enemy;
    public int Count = 5;
}

[CreateAssetMenu(menuName = "ScriptableObjects/Wave")]
public class WaveConfig : ScriptableObject
{
    public SpawnGroup[] Groups; // salen en orden: primero todo el grupo 1, después el 2...
    public float SpawnInterval = 1f; // segundos entre cada enemigo

    public int TotalEnemies()
    {
        int total = 0;
        for (int i = 0; i < Groups.Length; i++)
            total += Mathf.Max(0, Groups[i].Count);
        return total;
    }
}
