using UnityEngine;

[CreateAssetMenu(menuName = "CrazyOpti/Visual Settings")]
public class VisualSettings : ScriptableObject
{
    public Sprite[] Dust;
    public Sprite[] Explosion;
    public Sprite[] Fire;
    public float FramesPerSecond = 16f;
}
