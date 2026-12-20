using System;
using System.Collections.Generic;

public static class Pathfinding
{
    private static readonly int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
    private static readonly int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };

    // Finds the next step toward any free cell within `range` of the target.
    // If no such cell is reachable, steps toward the reachable cell closest to the target.
    // Returns false if there's nowhere useful to go.
    public static bool TryGetNextStep(BattleGrid grid, GridPos start, GridPos targetCell, float range, out GridPos next)
    {
        next = start;

        var visited = new bool[grid.Width, grid.Height];
        var parent = new GridPos[grid.Width, grid.Height];
        var queue = new Queue<GridPos>();

        visited[start.x, start.y] = true;
        queue.Enqueue(start);

        GridPos goal = start;
        bool foundGoal = false;
        GridPos fallback = start;
        int fallbackScore = Score(start, targetCell);

        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();

            if (cur.DistanceTo(targetCell) <= range)
            {
                goal = cur;
                foundGoal = true;
                break;
            }

            int score = Score(cur, targetCell);
            if (score < fallbackScore) { fallback = cur; fallbackScore = score; }

            for (int i = 0; i < 8; i++)
            {
                var n = new GridPos(cur.x + dx[i], cur.y + dy[i]);
                if (!grid.IsFree(n) || visited[n.x, n.y]) continue;

                visited[n.x, n.y] = true;
                parent[n.x, n.y] = cur;
                queue.Enqueue(n);
            }
        }

        GridPos destination = foundGoal ? goal : fallback;
        if (destination.Equals(start)) return false;

        // Walk back from the destination to the cell right after start
        var step = destination;
        while (!parent[step.x, step.y].Equals(start))
            step = parent[step.x, step.y];

        next = step;
        return true;
    }

    // Lower is better: primarily grid distance, tie-broken by straight-line distance
    public static int Score(GridPos a, GridPos b)
    {
        int ddx = a.x - b.x, ddy = a.y - b.y;
        int cheb = Math.Max(Math.Abs(ddx), Math.Abs(ddy));
        return cheb * 10000 + ddx * ddx + ddy * ddy;
    }
}