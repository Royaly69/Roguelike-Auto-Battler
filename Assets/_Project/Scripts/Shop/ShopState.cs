using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum BuyResult { Ok, NotEnoughGold, InventoryFull, BenchFull, AlreadySold, InvalidOffer }

// One thing for sale: either an item or a unit
public class ShopOffer
{
    public readonly ItemDefinition item;   // null for a unit offer
    public readonly UnitDefinition unit;   // null for an item offer
    public readonly int price;
    public bool Sold { get; set; }

    private ShopOffer(ItemDefinition item, UnitDefinition unit, int price)
    {
        this.item = item;
        this.unit = unit;
        this.price = price;
    }

    public static ShopOffer ForItem(ItemDefinition item, int price) => new ShopOffer(item, null, price);
    public static ShopOffer ForUnit(UnitDefinition unit, int price) => new ShopOffer(null, unit, price);

    public bool IsUnit => unit != null;
    public string DisplayName => IsUnit ? unit.displayName : item.displayName;
    public Rarity Rarity => IsUnit ? unit.rarity : item.rarity;
}

// Plain class, created and owned by GameFlow. Views get it passed in, nothing looks it up
public class ShopState
{
    public GoldWallet Wallet { get; } = new GoldWallet();
    public IReadOnlyList<ShopOffer> Offers => offers;
    public event Action Changed;   // offers changed (opened, bought from)

    private readonly ShopConfig config;
    private readonly LoadoutState loadout;
    private readonly BoardState board;
    private List<ShopOffer> offers = new List<ShopOffer>();
    private int visitCount;

    public ShopState(ShopConfig config, LoadoutState loadout, BoardState board)
    {
        this.config = config;
        this.loadout = loadout;
        this.board = board;
    }

    // GameFlow calls this once per finished round, win or loss
    public void PayRoundIncome() => Wallet.Add(config.baseGoldPerRound);

    // GameFlow calls this when the Shop phase starts. A fresh stock every visit, including after a loss
    public void Open(int runSeed, int roundIndex, int stageIndex)
    {
        offers = ShopGenerator.Generate(config, runSeed, roundIndex, stageIndex, visitCount++);
        Changed?.Invoke();

        Debug.Log($"[Shop] visit {visitCount}, round {roundIndex + 1}, stage {stageIndex}: " +
                  string.Join(", ", offers.Select(o => $"{o.DisplayName} ({o.Rarity}, {o.price}g)")));
    }

    public BuyResult TryBuy(int offerIndex)
    {
        if (offerIndex < 0 || offerIndex >= offers.Count) return BuyResult.InvalidOffer;

        var offer = offers[offerIndex];
        if (offer.Sold) return BuyResult.AlreadySold;
        if (!Wallet.CanAfford(offer.price)) return BuyResult.NotEnoughGold;

        // Place it first so a full inventory or bench never costs gold
        if (offer.IsUnit)
        {
            if (!board.AddToBench(new RosterUnit(offer.unit, new List<ItemDefinition>()))) return BuyResult.BenchFull;
        }
        else if (!loadout.TryAddToInventory(offer.item)) return BuyResult.InventoryFull;

        Wallet.TrySpend(offer.price);   // can't fail, affordability was checked above
        offer.Sold = true;
        Changed?.Invoke();
        return BuyResult.Ok;
    }

    // What the sell box shows while an item is held
    public int SellValue(ItemDefinition item) => config.SellValueOf(item);

    // Called when a held item is dropped on the sell box. Works from inventory or from a unit slot
    public bool TrySell(ItemLocation from, out int goldEarned)
    {
        goldEarned = 0;
        if (!loadout.TryRemove(from, out var item)) return false;

        goldEarned = config.SellValueOf(item);
        Wallet.Add(goldEarned);
        return true;
    }
}
