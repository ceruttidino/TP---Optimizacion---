using UnityEngine;

[CreateAssetMenu(menuName = "Outpost/Game Settings")]
public class GameSettings : ScriptableObject
{
    public float NexusHealth = 100f;
    public float SpawnRadius = 10f;
    public int StartingTroopAmount = 3;
    public int StartingMoney = 50;
    public GameObject HealthBarPrefab;
    public Sprite RangeCircleSprite;
    public ParticleSystem DeathVfx;   // NUEVO: explosión al morir un enemigo
    public ParticleSystem HitVfx;     // NUEVO: chispazo cuando pega una bala o un golpe
}