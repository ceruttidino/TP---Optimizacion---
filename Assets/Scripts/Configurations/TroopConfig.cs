using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Troop")]
public class TroopConfig : ScriptableObject
{
    public GameObject Prefab;
    public GameObject ProjectilePrefab;
    public float MaxHealth = 20f;
    public float Speed = 2f;
    public float Damage = 5f;
    public float AttackRange = 2f;
    public float AttackCooldown = 1f;
    public float ProjectileSpeed = 10f;
    public int BuyCost = 20;
    public int UpgradeCost = 30;
}
