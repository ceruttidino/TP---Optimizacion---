using System.Collections.Generic;
using UnityEngine;

// cuántas tropas de cada tipo tenés.
public class Inventory
{
    private Dictionary<TroopConfig, int> counts = new Dictionary<TroopConfig, int>();

    public int GetCount(TroopConfig troop)
    {
        int count;
        counts.TryGetValue(troop, out count); // si no está, count queda en 0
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
