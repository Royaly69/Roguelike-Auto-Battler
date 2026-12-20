using System;

// Where an item lives: an inventory slot, or a slot on a roster unit
public readonly struct ItemLocation : IEquatable<ItemLocation>
{
    public readonly RosterUnit unit;   // null means the inventory
    public readonly int slot;

    private ItemLocation(RosterUnit unit, int slot) { this.unit = unit; this.slot = slot; }

    public static ItemLocation Inventory(int slot) => new ItemLocation(null, slot);
    public static ItemLocation OnUnit(RosterUnit unit, int slot) => new ItemLocation(unit, slot);

    public bool IsInventory => unit == null;

    public bool Equals(ItemLocation o) => ReferenceEquals(unit, o.unit) && slot == o.slot;
    public override bool Equals(object obj) => obj is ItemLocation o && Equals(o);
    public override int GetHashCode() => (unit != null ? unit.GetHashCode() : 0) * 31 + slot;
}