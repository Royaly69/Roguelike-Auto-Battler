using System.Collections.Generic;
using UnityEngine;

// A unit the player owns. Persists between fights; the sim's Unit is built fresh from this each battle.
public class RosterUnit
{
    public const int MaxSlots = 5;   // layout stacks rows of 3, so 5 = a row of 3 plus a row of 2

    public UnitDefinition Definition { get; }
    public int ExtraSlots { get; set; }   // granted by upgrades later

    public int SlotCount => Mathf.Clamp(Definition.itemSlots + ExtraSlots, 0, MaxSlots);

    private readonly ItemDefinition[] slots = new ItemDefinition[MaxSlots];

    public RosterUnit(UnitDefinition definition, IEnumerable<ItemDefinition> startingItems = null)
    {
        Definition = definition;
        if (startingItems == null) return;

        int i = 0;
        foreach (var item in startingItems)
        {
            if (item == null) continue;
            if (i >= SlotCount)
            {
                Debug.LogWarning($"{definition.displayName}: more starting items than slots, extras ignored");
                break;
            }
            slots[i++] = item;
        }
    }

    public ItemDefinition GetItem(int slot) => slots[slot];
    public void SetItem(int slot, ItemDefinition item) => slots[slot] = item;

    public IEnumerable<ItemDefinition> EquippedItems()
    {
        foreach (var item in slots)
            if (item != null) yield return item;
    }
}