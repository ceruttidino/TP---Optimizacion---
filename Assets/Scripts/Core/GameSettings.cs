using UnityEngine;

// configuración general de la partida
[CreateAssetMenu(menuName = "ScriptableObjects/Game Settings")]
public class GameSettings : ScriptableObject
{
    public float NexusHealth = 100f;
    public float SpawnRadius = 10f;
    public int StartingTroopAmount = 3;
    public int StartingMoney = 50;
    public GameObject HealthBarPrefab;
    public Sprite RangeCircleSprite;
}
