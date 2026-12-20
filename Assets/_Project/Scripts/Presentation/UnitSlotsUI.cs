using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The rows of item slots floating above one unit (3 per row, extra rows stack upward)
public class UnitSlotsUI : MonoBehaviour
{
    private const int SlotsPerRow = 3;

    public event Action<ItemSlotUI, PointerEventData> SlotPressed;
    public event Action<ItemSlotUI, bool> SlotHoverChanged;

    private RosterUnit unit;
    private LoadoutState loadout;
    private Transform follow;
    private Vector3 offset;
    private Camera cam;
    private float spacing;
    private readonly List<ItemSlotUI> slots = new List<ItemSlotUI>();

    public void Init(RosterUnit unit, LoadoutState loadout, Transform follow, ItemSlotUI slotPrefab,
                     Camera cam, Vector3 offset, float worldScale, float spacing)
    {
        this.unit = unit;
        this.loadout = loadout;
        this.follow = follow;
        this.cam = cam;
        this.offset = offset;
        this.spacing = spacing;

        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cam;
        gameObject.AddComponent<GraphicRaycaster>();

        var rect = (RectTransform)transform;
        rect.sizeDelta = new Vector2(200f, 120f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.localScale = Vector3.one * worldScale;

        for (int i = 0; i < RosterUnit.MaxSlots; i++)
        {
            var slot = Instantiate(slotPrefab, transform);
            slot.Bind(ItemLocation.OnUnit(unit, i));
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

    // Lays out only the slots this unit currently has, so unlocking slot 4 or 5 needs no extra work
    private void Refresh()
    {
        int count = unit.SlotCount;

        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            bool active = i < count;
            slot.gameObject.SetActive(active);
            if (!active) continue;

            int row = i / SlotsPerRow;
            int col = i % SlotsPerRow;
            int inRow = Mathf.Min(SlotsPerRow, count - row * SlotsPerRow);

            var rt = (RectTransform)slot.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2((col - (inRow - 1) * 0.5f) * spacing, row * spacing);
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;

            slot.SetItem(loadout.Get(slot.Location));
        }
    }

    private void LateUpdate()
    {
        if (follow == null) { Destroy(gameObject); return; }

        transform.position = follow.position + offset;
        transform.rotation = cam.transform.rotation;   // always face the camera
    }
}