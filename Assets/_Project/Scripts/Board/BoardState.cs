using System;
using System.Collections.Generic;

public class BoardState
{
    // Bench sits below the player's zone, with row -1 left empty as the gap.
    // Using real coordinates means the view and input code treat it like any other cell.
    public const int BenchRow = -2;

    public int Width { get; }
    public int ZoneHeight { get; }   // player zone is rows 0 .. ZoneHeight-1
    public int DeployCap { get; set; }

    public event Action OnChanged;

    private readonly Dictionary<GridPos, RosterUnit> units = new Dictionary<GridPos, RosterUnit>();

    public BoardState(int width, int zoneHeight, int deployCap)
    {
        Width = width;
        ZoneHeight = zoneHeight;
        DeployCap = deployCap;
    }

    public IEnumerable<KeyValuePair<GridPos, RosterUnit>> Units => units;

    public bool IsBoardCell(GridPos p) => p.x >= 0 && p.x < Width && p.y >= 0 && p.y < ZoneHeight;
    public bool IsBenchCell(GridPos p) => p.x >= 0 && p.x < Width && p.y == BenchRow;
    public bool IsValidCell(GridPos p) => IsBoardCell(p) || IsBenchCell(p);

    public RosterUnit GetAt(GridPos p) => units.TryGetValue(p, out var u) ? u : null;

    public IEnumerable<KeyValuePair<GridPos, RosterUnit>> Deployed()
    {
        foreach (var kv in units)
            if (IsBoardCell(kv.Key)) yield return kv;
    }

    public int DeployedCount
    {
        get
        {
            int count = 0;
            foreach (var kv in units) if (IsBoardCell(kv.Key)) count++;
            return count;
        }
    }

    public bool AddToBench(RosterUnit unit)
    {
        for (int x = 0; x < Width; x++)
        {
            var cell = new GridPos(x, BenchRow);
            if (units.ContainsKey(cell)) continue;

            units[cell] = unit;
            OnChanged?.Invoke();
            return true;
        }
        return false;   // bench full
    }

    public bool CanMove(GridPos from, GridPos to)
    {
        if (!IsValidCell(from) || !IsValidCell(to) || from.Equals(to)) return false;
        if (!units.ContainsKey(from)) return false;

        // Bench -> empty board cell adds a deployed unit, so it's the only move the cap can block.
        // Swaps never change the deployed count.
        bool toEmpty = !units.ContainsKey(to);
        if (toEmpty && IsBenchCell(from) && IsBoardCell(to) && DeployedCount >= DeployCap) return false;

        return true;
    }

    // Moves the unit, or swaps if the destination is occupied
    public bool Move(GridPos from, GridPos to)
    {
        if (!CanMove(from, to)) return false;

        var mover = units[from];
        if (units.TryGetValue(to, out var other)) units[from] = other;
        else units.Remove(from);
        units[to] = mover;

        OnChanged?.Invoke();
        return true;
    }
}