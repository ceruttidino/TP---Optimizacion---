using System;

public class CurrencyManager
{
    public int Money { get; private set; }

    public event Action<int> Changed; // para la UI

    public CurrencyManager(int startingMoney)
    {
        Money = startingMoney;
    }

    public void Add(int amount)
    {
        Money += amount;
        Changed?.Invoke(Money);
    }

    public bool TrySpend(int amount)
    {
        if (Money < amount)
            return false;

        Money -= amount;
        Changed?.Invoke(Money);
        return true;
    }
}
