using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryView : MonoBehaviour
{
    [SerializeField] private RectTransform container;   // has a GridLayoutGroup (3 columns)
    [SerializeField] private ItemSlotUI slotPrefab;

    public event Action<ItemSlotUI, PointerEventData> SlotPressed;
    public event Action<ItemSlotUI, bool> SlotHoverChanged;
    private LoadoutState loadout;
    private readonly List<ItemSlotUI> slots = new List<ItemSlotUI>();

    public void Init(LoadoutState loadout)
    {
        this.loadout = loadout;

        for (int i = 0; i < loadout.InventoryCapacity; i++)
        {
            var slot = Instantiate(slotPrefab, container);
            slot.Bind(ItemLocation.Inventory(i));
            slot.Pressed += (s, d) => SlotPressed?.Invoke(s, d);
            slot.HoverChanged += (s, h) => SlotHoverChanged?.Invoke(s, h);
            slots.Add(slot);
        }

        loadout.OnChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (loadout != null) loadout.OnChanged -= Refresh;
    }

    private void Refresh()
    {
        foreach (var slot in slots) slot.SetItem(loadout.Get(slot.Location));
    }
}