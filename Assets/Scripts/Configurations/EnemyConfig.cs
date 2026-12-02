using UnityEngine;

[CreateAssetMenu(menuName = "CrazyOpti/Enemy")]
public class EnemyConfig : ScriptableObject
{
    public GameObject Prefab;
    public float MaxHealth = 10f;
    public float Speed = 2f;
    public float Damage = 5f;
    public float AttackCooldown = 1f;
    public float AttackRange = 0.5f;
    public float PersueRange = 3f;
    public int ShardsDropAmount = 5;
    public float ShakeOnDeath = 0f;   // NUEVO: 0 = no sacude la cámara al morir. Para el Élite, 0.3
}