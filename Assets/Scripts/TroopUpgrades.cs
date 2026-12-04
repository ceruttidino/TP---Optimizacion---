using System.Collections.Generic;
using UnityEngine;

public class TroopUpgrades
{
    public const int MaxLevel = 3;
    private const float BonusPerLevel = 0.25f;

    private Dictionary<TroopConfig, int> levels = new Dictionary<TroopConfig, int>();

    public int GetLevel(TroopConfig troop)
    {
        int level;
        levels.TryGetValue(troop, out level);
        return level;
    }

    public void LevelUp(TroopConfig troop)
    {
        levels[troop] = GetLevel(troop) + 1;
    }

    public float GetMultiplier(TroopConfig troop)
    {
        return 1f + GetLevel(troop) * BonusPerLevel;
    }
}
