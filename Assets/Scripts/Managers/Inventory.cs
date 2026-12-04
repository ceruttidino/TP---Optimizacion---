using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    private Dictionary<TroopConfig, int> counts = new Dictionary<TroopConfig, int>();

    public int GetCount(TroopConfig troop)
    {
        int count;
        counts.TryGetValue(troop, out count);
        return count;
    }

    public void Add(TroopConfig troop, int amount)
    {
        counts[troop] = GetCount(troop) + amount;
    }

    public bool TryTake(TroopConfig troop)
    {
        if (GetCount(troop) <= 0)
            return false;

        counts[troop] = GetCount(troop) - 1;
        return true;
    }
}
