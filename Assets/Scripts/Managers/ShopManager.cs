using UnityEngine;

public class ShopManager
{
    private CurrencyManager currencyManager;
    private Inventory inventory;
    private TroopUpgrades troopUpgrades;

    public ShopManager(CurrencyManager currencyManager, Inventory inventory, TroopUpgrades troopUpgrades)
    {
        this.currencyManager = currencyManager;
        this.inventory = inventory;
        this.troopUpgrades = troopUpgrades;
    }

    public bool TryBuy(TroopConfig troop)
    {
        if (!currencyManager.TrySpend(troop.BuyCost))
        {
            Debug.Log("No te alcanza para " + troop.name + " (cuesta $" + troop.BuyCost + ", tenés $" + currencyManager.Money + ")");
            return false;
        }

        inventory.Add(troop, 1);
        Debug.Log("Compraste " + troop.name + ". Ahora tenés " + inventory.GetCount(troop) + " | Dinero: $" + currencyManager.Money);
        return true;
    }

    // Cada nivel cuesta más: nivel 1 = UpgradeCost, nivel 2 = UpgradeCost*2, nivel 3 = UpgradeCost*3
    public int GetUpgradeCost(TroopConfig troop)
    {
        return troop.UpgradeCost * (troopUpgrades.GetLevel(troop) + 1);
    }

    public bool TryUpgrade(TroopConfig troop)
    {
        if (troopUpgrades.GetLevel(troop) >= TroopUpgrades.MaxLevel)
        {
            Debug.Log(troop.name + " ya está al nivel máximo");
            return false;
        }

        int cost = GetUpgradeCost(troop);
        if (!currencyManager.TrySpend(cost))
        {
            Debug.Log("No te alcanza para mejorar " + troop.name + " (cuesta $" + cost + ", tenés $" + currencyManager.Money + ")");
            return false;
        }

        troopUpgrades.LevelUp(troop);
        Debug.Log(troop.name + " mejorada a nivel " + troopUpgrades.GetLevel(troop) + " | Dinero: $" + currencyManager.Money);
        return true;
    }
}
