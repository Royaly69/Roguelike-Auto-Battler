using System;

public readonly struct GridPos : IEquatable<GridPos>
{
    public readonly int x, y;
    public GridPos(int x, int y) { this.x = x; this.y = y; }

    // Chebyshev distance: diagonals count as 1, so range 1 = all 8 surrounding tiles
    public int DistanceTo(GridPos o) => Math.Max(Math.Abs(x - o.x), Math.Abs(y - o.y));

    public bool Equals(GridPos o) => x == o.x && y == o.y;
    public override bool Equals(object obj) => obj is GridPos o && Equals(o);
    public override int GetHashCode() => x * 397 ^ y;
}