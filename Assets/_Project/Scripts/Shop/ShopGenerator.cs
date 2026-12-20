using System;
using System.Collections.Generic;
using System.Linq;

// Pure function: same inputs always give the same stock. No Unity state, no scene lookups
public static class ShopGenerator
{
    public static List<ShopOffer> Generate(ShopConfig config, int runSeed, int roundIndex, int stageIndex, int visitIndex)
    {
        // visitIndex is what makes the stock change after a loss: roundIndex doesn't advance then
        var rng = new System.Random(unchecked(runSeed * 73856093 ^ roundIndex * 19349663 ^ visitIndex * 83492791));
        var offers = new List<ShopOffer>();

        // Fixed order (items, then units) so the seeded rolls stay reproducible
        foreach (var item in Pick(rng, config, stageIndex, config.itemPool, config.itemOffers, i => i.rarity))
            offers.Add(ShopOffer.ForItem(item, config.PriceOf(item)));

        foreach (var unit in Pick(rng, config, stageIndex, config.unitPool, config.unitOffers, u => u.rarity))
            offers.Add(ShopOffer.ForUnit(unit, config.PriceOf(unit)));

        return offers;
    }

    // Shared by items and units: roll a rarity, then a random entry of that rarity, no duplicates
    private static List<T> Pick<T>(System.Random rng, ShopConfig config, int stageIndex,
                                   List<T> pool, int count, Func<T, Rarity> rarityOf) where T : UnityEngine.Object
    {
        var remaining = pool.Where(p => p != null).ToList();
        var picked = new List<T>();

        for (int n = 0; n < count && remaining.Count > 0; n++)
        {
            Rarity rarity = PickRarity(rng, config, stageIndex, remaining.Select(rarityOf).ToList());
            var candidates = remaining.Where(p => rarityOf(p) == rarity).ToList();
            var choice = candidates[rng.Next(candidates.Count)];

            remaining.Remove(choice);
            picked.Add(choice);
        }
        return picked;
    }

    // Only rarities that still have entries left can be rolled, so a thin pool never dead-ends
    private static Rarity PickRarity(System.Random rng, ShopConfig config, int stageIndex, List<Rarity> available)
    {
        var rarities = (Rarity[])Enum.GetValues(typeof(Rarity));
        var weights = new float[rarities.Length];
        float total = 0f;

        for (int i = 0; i < rarities.Length; i++)
        {
            if (!available.Contains(rarities[i])) continue;
            weights[i] = config.WeightFor(rarities[i], stageIndex);
            total += weights[i];
        }

        // Every available rarity has weight 0: fall back to whatever is left
        if (total <= 0f) return available[0];

        double roll = rng.NextDouble() * total;
        Rarity chosen = available[0];
        for (int i = 0; i < rarities.Length; i++)
        {
            if (weights[i] <= 0f) continue;
            chosen = rarities[i];   // fallback = last valid rarity
            roll -= weights[i];
            if (roll <= 0.0) break;
        }
        return chosen;
    }
}
