using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item")]
public class ItemDefinition : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    [TextArea] public string description;

    // Drives shop price and how often the shop offers it. Price itself lives in ShopConfig
    public Rarity rarity;

    public List<StatBonus> statBonuses = new List<StatBonus>();
    public List<AbilityDefinition> abilities = new List<AbilityDefinition>();
}
