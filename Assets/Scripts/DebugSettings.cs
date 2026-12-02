using UnityEngine;

[CreateAssetMenu(menuName = "CrazyOpti/Debug Settings")]
public class DebugSettings : ScriptableObject
{
    [Header("Profiling")]
    public bool UsePooling = true;          
    public EnemyConfig StressEnemy;         
    public int StressCount = 300;           

    [Header("Teclas de debug")]
    public bool EnableDebugKeys = true;   
}