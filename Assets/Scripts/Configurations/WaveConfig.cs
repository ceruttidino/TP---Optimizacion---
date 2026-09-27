using UnityEngine;

[CreateAssetMenu(menuName = "Outpost/Wave")]
public class WaveConfig : ScriptableObject
{
    public EnemyConfig[] Enemies;     // en el orden en que salen
    public float SpawnInterval = 1f;  // segundos entre cada enemigo
}
