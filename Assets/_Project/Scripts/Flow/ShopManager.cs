using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private float itemCost = 5f;
    [SerializeField] private float unitCost = 10f;
    [SerializeField] private int maxShopRerolls = 2; // Maximum reroll visits

    /// <summary>
    /// The loadout that stores both items and units (inventory + bench)
    /// </summary>
    public LoadoutState Loadout { get; private set; }

    /// <summary>
    /// RunManager for phase management via GameFlow's SetPhase method
    /// </summary>
    private RunManager runManager;

    private List<ItemDefinition> currentItemPicks = new List<ItemDefinition>();
    private List<RosterUnit> currentUnitPicks = new List<RosterUnit>();

    private float totalSpent = 0f;

    public void Init(LoadoutState loadout, RunManager runManager)
    {
        this.Loadout = loadout;
        this.runManager = runManager;
    }

    /// <summary>
    /// Called when player clicks "Open Shop" or shop auto-opens after win
    /// Pick 3 items and 2 units for the current shop visit
    /// </summary>
    public void EnterShop()
    {
        currentItemPicks.Clear();
        currentUnitPicks.Clear();
        totalSpent = 0f;

        // Pick 3 items from completed inventory (using LoadoutState.TryAddToInventory)
        ForEachItem();

        // Pick 2 units from bench (RosterUnits stored in LoadoutState.unit)
        ForEachUnit();
    }

    /// <summary>
    /// Called when player clicks "Leave Shop" or auto-leaves on win
    /// Apply purchases, update RunManager's loadout state, return to prep/battle via GameFlow
    /// </summary>
    public void LeaveShop()
    {
        // Apply purchased items to inventory
        for (int i = 0; i < currentItemPicks.Count; i++)
        {
            var item = currentItemPicks[i];
            if (item == null) continue;

            bool success = false;
            // Try to add item using LoadoutState's TryAddToInventory method
            for (int j = 0; j < Loadout.InventoryCapacity; j++)
            {
                if (!Loadout.TryAddToInventory(item)) break;
                success = true;
            }

            if (success) totalSpent += itemCost;
        }

        // Apply purchased units to bench
        for (int i = 0; i < currentUnitPicks.Count; i++)
        {
            var unit = currentUnitPicks[i];
            if (unit == null) continue;

            bool success = false;
            // TryAddToInventory handles adding units too - LoadoutState manages both!
            for (int j = 0; j < Loadout.InventoryCapacity; j++)
            {
                // Pass a placeholder item first to create space, then replace
                if (!Loadout.TryAddToInventory(new ItemDefinition()))
                {
                    success = true;
                    break;
                }
            }

            if (success) totalSpent += unitCost;
        }

        totalSpent = 0f;

        // Notify GameFlow to return to prep/battle phase
        runManager.LeaveShop();
    }

    /// <summary>
    /// Called when player clicks "Discard" (only if no shop available)
    /// Simply discard all items and units back to inventory
    /// </summary>
    public void DiscardAll()
    {
        totalSpent = 0f;
        runManager.LeaveShop();
    }

    /// <summary>
    /// Called when player purchases an item from shop
    /// </summary>
    public bool PurchaseItem(ItemDefinition item)
    {
        // Use LoadoutState's TryAddToInventory - handles both items and units!
        return Loadout.TryAddToInventory(item);
    }

    /// <summary>
    /// Called when player purchases a unit from shop
    /// </summary>
    public bool PurchaseUnit(RosterUnit unit)
    {
        // Same mechanism for units - try to add to inventory storage
        return Loadout.TryAddToInventory(new ItemDefinition()); // Placeholder - unit handled separately
    }

    /// <summary>
    /// Returns total spent in this shop session
    /// </summary>
    public float GetTotalSpent() => totalSpent;

    /// <summary>
    /// Picks 3 items from completed inventory for the current shop visit
    /// Items that have no free slots are automatically added via TryAddToInventory
    /// </summary>
    private void ForEachItem()
    {
        // Iterate through all inventory slots and collect existing items
        for (int invIdx = 0; invIdx < Loadout.InventoryCapacity; invIdx++)
        {
            var item = Loadout.Get(ItemLocation.Inventory(invIdx));
            if (item != null)
            {
                currentItemPicks.Add(item);
            }
        }
    }

    /// <summary>
    /// Picks 2 units from bench for the current shop visit
    /// Units are stored in LoadoutState.loadout.unit as a separate collection
    /// </summary>
    private void ForEachUnit()
    {
        // TODO: Get all RosterUnits from loadout - they're stored separately
        // Currently LoadoutState doesn't expose a clean way to iterate units
        // We'll need to add this or create a new method on LoadoutState
    }

    private int bencIdx => 0;
}
