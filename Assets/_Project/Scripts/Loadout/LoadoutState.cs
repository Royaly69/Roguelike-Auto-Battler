using System;
using System.Collections.Generic;

// Owns the inventory and every rule about moving items between inventory and unit slots
public class LoadoutState
{
    public int InventoryCapacity => inventory.Length;
    public bool Locked { get; set; }                    // true during combat
    public bool DiscardAllowed { get; set; } = true;    // the shop phase will turn this off

    public event Action OnChanged;

    private readonly ItemDefinition[] inventory;

    public LoadoutState(int inventoryCapacity)
    {
        inventory = new ItemDefinition[inventoryCapacity];
    }

    public bool IsValid(ItemLocation loc)
    {
        if (loc.slot < 0) return false;
        return loc.IsInventory ? loc.slot < inventory.Length : loc.slot < loc.unit.SlotCount;
    }

    public ItemDefinition Get(ItemLocation loc)
    {
        if (!IsValid(loc)) return null;
        return loc.IsInventory ? inventory[loc.slot] : loc.unit.GetItem(loc.slot);
    }

    private void Set(ItemLocation loc, ItemDefinition item)
    {
        if (loc.IsInventory) inventory[loc.slot] = item;
        else loc.unit.SetItem(loc.slot, item);
    }

    // Shop rewards will use this
    public bool TryAddToInventory(ItemDefinition item)
    {
        if (item == null) return false;

        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] != null) continue;
            inventory[i] = item;
            OnChanged?.Invoke();
            return true;
        }
        return false;
    }

    public bool CanMove(ItemLocation from, ItemLocation to)
    {
        if (Locked) return false;
        if (!IsValid(from) || !IsValid(to) || from.Equals(to)) return false;
        return Get(from) != null;
    }

    // Moves the item, or swaps if the destination is occupied
    public bool Move(ItemLocation from, ItemLocation to)
    {
        if (!CanMove(from, to)) return false;

        var moving = Get(from);
        var other = Get(to);
        Set(to, moving);
        Set(from, other);   // null if the destination was empty, so this clears the source
        OnChanged?.Invoke();
        return true;
    }

    // Dropping on a unit itself: first free slot, or reject if it has none
    public bool TryEquipFirstFree(ItemLocation from, RosterUnit unit)
    {
        for (int i = 0; i < unit.SlotCount; i++)
        {
            if (unit.GetItem(i) == null) return Move(from, ItemLocation.OnUnit(unit, i));
        }
        return false;
    }

    public bool Discard(ItemLocation loc)
    {
        if (Locked || !DiscardAllowed || !IsValid(loc) || Get(loc) == null) return false;

        Set(loc, null);
        OnChanged?.Invoke();
        return true;
    }
    public bool TryRemove(ItemLocation loc, out ItemDefinition item)
    {
        item = null;
        if (Locked || !IsValid(loc)) return false;
        item = Get(loc);
        if (item == null) return false;

        Set(loc, null);
        OnChanged?.Invoke();
        return true;
    }
}