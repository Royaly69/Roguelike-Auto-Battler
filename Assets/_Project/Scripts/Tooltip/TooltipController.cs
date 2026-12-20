using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipController : MonoBehaviour
{
    [Header("Views")]
    [SerializeField] private TooltipView hoverView;
    [SerializeField] private TooltipView pinnedView;

    [Header("References")]
    [SerializeField] private GridSpace space;
    [SerializeField] private BoardView boardView;
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private BoardInput boardInput;
    [SerializeField] private ItemInput itemInput;
    [SerializeField] private Camera cam;
    [SerializeField] private BattleRunner battleRunner;
    [SerializeField] private float unitPickRadius = 45f;   // screen pixels

    [Header("Hover placement")]
    [SerializeField] private float gap = 12f;               // screen pixels between the slot and the tooltip
    [SerializeField] private float sideThreshold = 0.35f;   // how far from screen center (0-1 of half width) before going sideways

    private BoardState board;
    private LoadoutState loadout;
    private EncounterData encounter;

    private ItemSlotUI hoveredSlot;
    private ItemSlotUI shownSlot;
    private ItemDefinition shownItem;

    private Func<TooltipContent> pinnedBuilder;   // re-run to refresh; returns null if the thing is gone
    private bool lastLocked;

    private bool Holding => itemInput.IsHolding || boardInput.IsHolding;
    private bool pinnedIsLive;
    private float liveRefreshTimer;

    public void Init(BoardState board, LoadoutState loadout, EncounterData encounter)
    {
        this.board = board;
        this.loadout = loadout;
        this.encounter = encounter;
        if (cam == null) cam = Camera.main;

        inventoryView.SlotPressed += OnSlotPressed;
        boardView.SlotPressed += OnSlotPressed;
        inventoryView.SlotHoverChanged += OnSlotHoverChanged;
        boardView.SlotHoverChanged += OnSlotHoverChanged;
        loadout.OnChanged += RefreshPinned;
        pinnedView.CloseRequested += ClosePinned;

        hoverView.Hide();
        pinnedView.Hide();
    }

    public void SetEncounter(EncounterData encounter) => this.encounter = encounter;

    private void OnDestroy()
    {
        if (inventoryView != null)
        {
            inventoryView.SlotPressed -= OnSlotPressed;
            inventoryView.SlotHoverChanged -= OnSlotHoverChanged;
        }
        if (boardView != null)
        {
            boardView.SlotPressed -= OnSlotPressed;
            boardView.SlotHoverChanged -= OnSlotHoverChanged;
        }
        if (loadout != null) loadout.OnChanged -= RefreshPinned;
        if (pinnedView != null) pinnedView.CloseRequested -= ClosePinned;
    }

    private void Update()
    {
        if (loadout == null) return;

        bool locked = loadout.Locked;
        if (locked != lastLocked) { lastLocked = locked; ClosePinned(); }   // phase changed: whatever was pinned is stale

        UpdateLivePinned();
        UpdateHover();

        if (!Input.GetMouseButtonDown(1) || Holding) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;   // slots and the panel handle their own clicks

        if (locked && TryPinLiveUnit()) return;   // combat: units on the field are live sim units
        if (space.TryGetCellUnderRay(cam.ScreenPointToRay(Input.mousePosition), out GridPos cell) && TryPinUnitAt(cell)) return;

        ClosePinned();   // right-clicked empty space
    }
    

    // ---------- Hover ----------

    private void OnSlotHoverChanged(ItemSlotUI slot, bool entered)
    {
        if (entered) hoveredSlot = slot;
        else if (hoveredSlot == slot) hoveredSlot = null;
    }

    private void UpdateHover()
    {
        if (hoveredSlot != null && !hoveredSlot.isActiveAndEnabled) hoveredSlot = null;   // slot hid itself without an exit event

        ItemDefinition item = (hoveredSlot != null && !Holding) ? loadout.Get(hoveredSlot.Location) : null;

        if (item == null)
        {
            if (shownSlot != null) { hoverView.Hide(); shownSlot = null; shownItem = null; }
            return;
        }

        if (hoveredSlot == shownSlot && item == shownItem) return;

        shownSlot = hoveredSlot;
        shownItem = item;
        hoverView.Show(TooltipBuilder.ForItem(item));
        PlaceHover(hoveredSlot.GetScreenRect());
    }

    // Anchors the tooltip to the slot, always on the side facing the screen center, at a constant gap
    private void PlaceHover(Rect target)
    {
        var rect = hoverView.Rect;
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;

        Vector2 size = Vector2.Scale(rect.rect.size, rect.lossyScale);
        Vector2 screen = new Vector2(Screen.width, Screen.height);
        Vector2 fromCenter = (target.center - screen * 0.5f) / (screen * 0.5f);   // -1..1 per axis

        Vector2 pos;
        if (Mathf.Abs(fromCenter.x) > sideThreshold)
        {
            // Far from the middle horizontally: go sideways, toward the center
            pos.x = fromCenter.x < 0f ? target.xMax + gap : target.xMin - gap - size.x;
            pos.y = target.center.y - size.y * 0.5f;
        }
        else
        {
            // Near the middle: go above or below, toward the center
            pos.y = fromCenter.y < 0f ? target.yMax + gap : target.yMin - gap - size.y;
            pos.x = target.center.x - size.x * 0.5f;
        }

        // Clamp to the screen. Only the sliding axis moves, so the gap never changes.
        pos.x = Mathf.Clamp(pos.x, 0f, Mathf.Max(0f, screen.x - size.x));
        pos.y = Mathf.Clamp(pos.y, 0f, Mathf.Max(0f, screen.y - size.y));
        rect.position = pos;
    }

    // ---------- Pinned panel ----------

    private void OnSlotPressed(ItemSlotUI slot, PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Right || Holding) return;

        var loc = slot.Location;
        var item = loadout.Get(loc);
        if (item == null) { ClosePinned(); return; }   // empty slot counts as empty space

        // Closes itself if the item leaves that slot (discarded, swapped away)
        Pin(() => loadout.Get(loc) == item
            ? TooltipBuilder.ForItem(item, DiscardLabel, () => loadout.Discard(loc))
            : null);
    }

    private bool TryPinUnitAt(GridPos cell)
    {
        // Roster units. In combat the board holds live units instead, so only the bench counts then.
        var unit = board.GetAt(cell);
        if (unit != null && (!loadout.Locked || board.IsBenchCell(cell)))
        {
            Pin(() => TooltipBuilder.ForUnit(unit.Definition, unit.EquippedItems()));
            return true;
        }

        // Enemy previews (only visible before the fight)
        if (!loadout.Locked && encounter != null)
        {
            foreach (var e in encounter.enemies)
            {
                if (e.definition == null || e.cell.x != cell.x || e.cell.y != cell.y) continue;

                Pin(() => TooltipBuilder.ForUnit(e.definition, e.items, "Enemy", e.statScale));
                return true;
            }
        }

        return false;
    }
    private bool TryPinLiveUnit()
    {
        Unit unit = battleRunner.PickUnit(cam, Input.mousePosition, unitPickRadius);
        if (unit == null) return false;

        Pin(() => TooltipBuilder.ForLiveUnit(unit), true);
        return true;
    }

    private void UpdateLivePinned()
    {
        if (!pinnedIsLive) return;

        liveRefreshTimer -= Time.deltaTime;
        if (liveRefreshTimer > 0f) return;

        liveRefreshTimer = 0.2f;   // refresh a few times a second, not every frame
        RefreshPinned();
    }

    private string DiscardLabel => (loadout.DiscardAllowed && !loadout.Locked) ? "Discard" : null;

    private void Pin(Func<TooltipContent> builder, bool live = false)
    {
        pinnedBuilder = builder;   // replaces whatever was pinned before
        pinnedIsLive = live;
        liveRefreshTimer = 0f;
        RefreshPinned();
    }

    private void RefreshPinned()
    {
        if (pinnedBuilder == null) return;

        var content = pinnedBuilder();
        if (content == null) { ClosePinned(); return; }
        pinnedView.Show(content);
    }

    // Also wired to the panel's X button
    public void ClosePinned()
    {
        pinnedBuilder = null;
        pinnedView.Hide();
        pinnedIsLive = false;
    }
}