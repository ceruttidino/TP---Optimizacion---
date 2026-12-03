using System;
using UnityEngine;

[CreateAssetMenu(menuName = "CrazyOpti/Sound Settings")]
public class SoundSettings : ScriptableObject
{
    [Header("Música")]
    public AudioClip PreparationMusic;
    public AudioClip CombatMusic;

    [Header("Ambiente (en loop)")]
    public AudioClip NightAmbience;
    public AudioClip BattleAmbience;

    [Header("Efectos (se elige uno al azar)")]
    public AudioClip[] BowShots;
    public AudioClip[] ArrowHits;
    public AudioClip[] SwordHits;
    public AudioClip[] CastleHits;

    [Header("Volúmenes")]
    public SoundVolumes Volumes;
}

[Serializable]
public class SoundVolumes
{
    [Range(0f, 1f)] public float Music = 0.4f;
    [Range(0f, 1f)] public float Ambience = 0.35f;
    [Range(0f, 1f)] public float Effects = 0.7f;
}