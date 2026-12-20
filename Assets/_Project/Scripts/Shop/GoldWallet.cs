using System;

public class GoldWallet
{
    public int Gold { get; private set; }
    public event Action<int> Changed;   // passes the new total

    public bool CanAfford(int amount) => Gold >= amount;

    public void Add(int amount)
    {
        if (amount <= 0) return;
        Gold += amount;
        Changed?.Invoke(Gold);
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || Gold < amount) return false;
        Gold -= amount;
        Changed?.Invoke(Gold);
        return true;
    }
}
