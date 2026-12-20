using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ShopStock : ScriptableObject
{
    [Tooltip("Number of items in this stock offering")]
    public int Count { get; set; } = 3;
    
    private List<ItemDefinition> items;
    
    public ShopStock()
    {
        items = new List<ItemDefinition>();
    }
    
    public void AddToStock(ItemDefinition item, int price)
    {
        if (!items.Contains(item))
        {
            items.Add(item);
        }
    }
    
    public void Clear()
    {
        items.Clear();
    }
    
    public ItemDefinition GetRandomItem()
    {
        if (items.Count == 0) return null;
        int idx = Random.Range(0, items.Count);
        return items[idx];
    }
}
