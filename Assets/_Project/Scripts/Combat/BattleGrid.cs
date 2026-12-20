public class BattleGrid
{
    public int Width { get; }
    public int Height { get; }
    private readonly Unit[,] cells;

    public BattleGrid(int width, int height)
    {
        Width = width;
        Height = height;
        cells = new Unit[width, height];
    }

    public bool InBounds(GridPos p) => p.x >= 0 && p.y >= 0 && p.x < Width && p.y < Height;
    public bool IsFree(GridPos p) => InBounds(p) && cells[p.x, p.y] == null;
    public void Place(Unit u, GridPos p) => cells[p.x, p.y] = u;
    public void Clear(GridPos p) => cells[p.x, p.y] = null;
}