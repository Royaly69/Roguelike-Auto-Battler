using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Run/Shop Config")]
public class ShopConfig : ScriptableObject
{
    [Header("Gold")]
    public int baseGoldPerRound = 50;                 // paid after every round, win or loss
    [Range(0f, 1f)] public float sellBackFraction = 0.4f;

    [Header("Stock")]
    public int itemOffers = 3;
    public int unitOffers = 2;
    public List<ItemDefinition> itemPool = new List<ItemDefinition>();
    public List<UnitDefinition> unitPool = new List<UnitDefinition>();

    // The arrays below are indexed by Rarity: Common, Uncommon, Rare
    [Header("Per rarity (Common, Uncommon, Rare)")]
    public float[] rarityWeights = { 60f, 30f, 10f };
    [Tooltip("Added to each weight per stage, so later stages favor higher rarities")]
    public float[] weightShiftPerStage = { -10f, 5f, 5f };
    [FormerlySerializedAs("priceByRarity")]
    public int[] itemPriceByRarity = { 50, 100, 200 };
    public int[] unitPriceByRarity = { 100, 200, 400 };

    public int PriceOf(ItemDefinition item) => itemPriceByRarity[(int)item.rarity];
    public int PriceOf(UnitDefinition unit) => unitPriceByRarity[(int)unit.rarity];

    public int SellValueOf(ItemDefinition item) => Mathf.FloorToInt(PriceOf(item) * sellBackFraction);

    public float WeightFor(Rarity rarity, int stageIndex)
    {
        int i = (int)rarity;
        return Mathf.Max(0f, rarityWeights[i] + weightShiftPerStage[i] * stageIndex);
    }

    // Keeps the arrays at one entry per rarity if someone edits them in the Inspector
    private void OnValidate()
    {
        int n = Enum.GetValues(typeof(Rarity)).Length;
        Array.Resize(ref rarityWeights, n);
        Array.Resize(ref weightShiftPerStage, n);
        Array.Resize(ref itemPriceByRarity, n);
        Array.Resize(ref unitPriceByRarity, n);
    }
}
