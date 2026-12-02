using System;
using UnityEngine;

[Serializable]
public class SpawnGroup
{
    public EnemyConfig Enemy;
    public int Count = 5;
}

[CreateAssetMenu(menuName = "CrazyOpti/Wave")]
public class WaveConfig : ScriptableObject
{
    public SpawnGroup[] Groups;
    public float SpawnInterval = 1f;
    public int BurstSize = 1;
    public int ClearBonus = 20;     

    public int TotalEnemies()
    {
        int total = 0;
        for (int i = 0; i < Groups.Length; i++)
            total += Mathf.Max(0, Groups[i].Count);
        return total;
    }
}