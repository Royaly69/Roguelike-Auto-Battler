using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoardView : MonoBehaviour
{
    [SerializeField] private GridSpace space;
    [SerializeField] private GameObject previewPrefab;   // fallback for definitions without a view prefab
    [SerializeField] private float holdHeight = 1.25f;   // how high a held unit floats above the floor
    [SerializeField] private Camera cam;                 // optional, falls back to Camera.main

    [Header("Item slots")]
    [SerializeField] private ItemSlotUI slotPrefab;
    [SerializeField] private Vector3 slotsOffset = new Vector3(0f, 1f, 0f);   // above the unit
    [SerializeField] private float slotsWorldScale = 0.006f;                  // world units per UI pixel
    [SerializeField] private float slotSpacing = 44f;                         // UI pixels between slot centers

    [Header("Colors")]
    [SerializeField] private Color zoneColor = new Color(0.25f, 0.35f, 0.5f);
    [SerializeField] private Color enemyZoneColor = new Color(0.55f, 0.2f, 0.2f);
    [SerializeField] private Color benchColor = new Color(0.35f, 0.35f, 0.35f);
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.2f);
    [SerializeField] private Color validColor = new Color(0.3f, 0.7f, 0.35f);
    [SerializeField] private Color unitColor = new Color(0.3f, 0.6f, 1f);
    [SerializeField] private Color enemyUnitColor = new Color(1f, 0.35f, 0.3f);

    public event Action<ItemSlotUI, PointerEventData> SlotPressed;
    public event Action<ItemSlotUI, bool> SlotHoverChanged;

    private BoardState board;
    private LoadoutState loadout;
    private GameObject root;
    private GridPos? selected;
    private RosterUnit heldUnit;
    private bool inCombat;
    private readonly Dictionary<GridPos, Renderer> tiles = new Dictionary<GridPos, Renderer>();
    private readonly Dictionary<RosterUnit, GameObject> unitViews = new Dictionary<RosterUnit, GameObject>();
    private readonly Dictionary<RosterUnit, UnitSlotsUI> slotViews = new Dictionary<RosterUnit, UnitSlotsUI>();
    private readonly List<GameObject> enemyViews = new List<GameObject>();

    public void Init(BoardState board, int totalRows, LoadoutState loadout)
    {
        this.board = board;
        this.loadout = loadout;
        if (cam == null) cam = Camera.main;
        root = new GameObject("BoardVisuals");

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < totalRows; y++) CreateTile(new GridPos(x, y));   // player + enemy side
            CreateTile(new GridPos(x, BoardState.BenchRow));
        }

        board.OnChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (board != null) board.OnChanged -= Refresh;
    }

    // Shows the enemy lineup before the fight. Call again whenever the encounter changes.
    public void ShowEncounter(EncounterData encounter)
    {
        foreach (var v in enemyViews)
            if (v != null) Destroy(v);
        enemyViews.Clear();

        if (encounter != null)
        {
            foreach (var e in encounter.enemies)
            {
                if (e.definition == null) continue;

                var view = CreatePreview(e.definition, enemyUnitColor);
                view.transform.position = space.CellToWorld(new GridPos(e.cell.x, e.cell.y));
                view.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // facing the player side
                enemyViews.Add(view);
            }
        }

        Refresh();
    }

    // In combat the real units occupy the board, so only bench previews stay visible
    public void SetCombat(bool value)
    {
        inCombat = value;
        Refresh();
    }

    public void SetSelection(GridPos? cell)
    {
        selected = cell;
        heldUnit = (cell.HasValue && board != null) ? board.GetAt(cell.Value) : null;
        Refresh();   // snaps the previously held unit back and repaints tiles
    }

    // Called every frame by BoardInput while a unit is held
    public void SetHeldPosition(Vector3 floorPoint)
    {
        if (heldUnit != null && unitViews.TryGetValue(heldUnit, out var view))
            view.transform.position = floorPoint + Vector3.up * holdHeight;
    }

    private GameObject CreatePreview(UnitDefinition def, Color color)
    {
        GameObject go;
        if (def != null && def.viewPrefab != null)
        {
            var unitView = Instantiate(def.viewPrefab, root.transform);
            unitView.enabled = false;   // inert: there's no sim unit to follow, and it would zero the scale
            go = unitView.gameObject;
        }
        else
        {
            go = Instantiate(previewPrefab, root.transform);
        }

        var rend = go.GetComponentInChildren<Renderer>();   // first renderer = body, same as UnitView
        if (rend != null) rend.material.color = color;
        return go;
    }

    private UnitSlotsUI CreateSlots(RosterUnit unit, Transform follow)
    {
        var go = new GameObject("UnitSlots", typeof(RectTransform));
        go.transform.SetParent(root.transform);

        var ui = go.AddComponent<UnitSlotsUI>();
        ui.SlotPressed += (s, d) => SlotPressed?.Invoke(s, d);
        ui.SlotHoverChanged += (s, h) => SlotHoverChanged?.Invoke(s, h);
        ui.Init(unit, loadout, follow, slotPrefab, cam, slotsOffset, slotsWorldScale, slotSpacing);
        return ui;
    }

    private void CreateTile(GridPos cell)
    {
        var tile = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(tile.GetComponent<Collider>());   // clicks are resolved by math, not physics
        tile.transform.SetParent(root.transform);
        tile.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        tile.transform.localScale = new Vector3(space.CellSize * 0.95f, space.CellSize * 0.95f, 1f);
        tile.transform.position = space.CellToFloor(cell) + Vector3.up * 0.01f;
        tiles[cell] = tile.GetComponent<Renderer>();
    }

    private void Refresh()
    {
        if (board == null) return;

        var present = new HashSet<RosterUnit>();

        foreach (var kv in board.Units)
        {
            present.Add(kv.Value);

            if (!unitViews.TryGetValue(kv.Value, out var view))
            {
                view = CreatePreview(kv.Value.Definition, unitColor);
                unitViews[kv.Value] = view;
                slotViews[kv.Value] = CreateSlots(kv.Value, view.transform);
            }

            bool onBench = board.IsBenchCell(kv.Key);
            view.SetActive(!inCombat || onBench);
            view.transform.rotation = onBench ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;   // bench faces the camera
            if (kv.Value != heldUnit) view.transform.position = space.CellToWorld(kv.Key);

            slotViews[kv.Value].gameObject.SetActive(!inCombat);   // item slots are a prep-phase thing
        }

        var stale = new List<RosterUnit>();
        foreach (var key in unitViews.Keys) if (!present.Contains(key)) stale.Add(key);
        foreach (var key in stale)
        {
            Destroy(unitViews[key]);
            unitViews.Remove(key);
            if (slotViews.TryGetValue(key, out var slotsUi)) { Destroy(slotsUi.gameObject); slotViews.Remove(key); }
        }

        foreach (var v in enemyViews)
            if (v != null) v.SetActive(!inCombat);

        RefreshTiles();
    }

    private void RefreshTiles()
    {
        foreach (var kv in tiles)
        {
            GridPos cell = kv.Key;
            Color c = BaseColor(cell);

            if (selected.HasValue)
            {
                if (cell.Equals(selected.Value)) c = selectedColor;
                else if (board.CanMove(selected.Value, cell)) c = validColor;
            }
            kv.Value.material.color = c;
        }
    }

    private Color BaseColor(GridPos cell)
    {
        if (board.IsBenchCell(cell)) return benchColor;
        if (board.IsBoardCell(cell)) return zoneColor;
        return enemyZoneColor;   // everything else on the grid is the enemy side
    }
}