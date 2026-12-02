using System;
using UnityEngine;

[Serializable]
public class ProjectileSettings
{
    public GameObject Prefab;            
    public float Speed = 10f;
    public float ExplosionRadius = 0f;  
}

[CreateAssetMenu(menuName = "CrazyOpti/Troop")]
public class TroopConfig : ScriptableObject
{
    public GameObject Prefab;
    public ProjectileSettings Projectile;  
    public float MaxHealth = 20f;
    public float Speed = 2f;
    public float Damage = 5f;
    public float AttackRange = 2f;
    public float AttackCooldown = 1f;
    public int BuyCost = 20;
    public int UpgradeCost = 30;
    public UnitAnimations Animations;                       
}