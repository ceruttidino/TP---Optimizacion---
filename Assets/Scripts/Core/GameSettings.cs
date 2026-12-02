using UnityEngine;

[CreateAssetMenu(menuName = "CrazyOpti/Game Settings")]
public class GameSettings : ScriptableObject
{
    [Header("Nexo")]
    public float NexusHealth = 100f;
    public float NexusRadius = 1f;                    

    [Header("Mapa")]
    public float SpawnMargin = 1.5f;                  
    public float BottomBarScreenFraction = 0.17f;   

    [Header("Inicio de partida")]
    public int StartingTroopAmount = 3;
    public int StartingMoney = 50;

    [Header("Prefabs y efectos")]
    public GameObject HealthBarPrefab;
    public Sprite RangeCircleSprite;
    public ParticleSystem DeathVfx;
    public ParticleSystem HitVfx;
}