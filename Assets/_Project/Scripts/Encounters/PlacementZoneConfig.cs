using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct RowRange { public int min, max; }

[CreateAssetMenu(menuName = "Run/Placement Zones")]
public class PlacementZoneConfig : ScriptableObject
{
    public int xMin = 0, xMax = 7;
    public RowRange tank = new RowRange { min = 6, max = 6 };
    public RowRange melee = new RowRange { min = 6, max = 8 };
    public RowRange ranged = new RowRange { min = 9, max = 11 };

    public RowRange RowsFor(UnitRole role)
    {
        switch (role)
        {
            case UnitRole.Tank: return tank;
            case UnitRole.Melee: return melee;
            default: return ranged;
        }
    }

    // Fixed enumeration order (y, then x) so seeded picks are reproducible
    public IEnumerable<Vector2Int> CellsFor(UnitRole role)
    {
        var rows = RowsFor(role);
        for (int y = rows.min; y <= rows.max; y++)
            for (int x = xMin; x <= xMax; x++)
                yield return new Vector2Int(x, y);
    }
}