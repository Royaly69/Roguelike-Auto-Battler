using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class EncounterPlacer
{
    // Most constrained role first, so melee can't take the front-row tiles tanks need
    static readonly UnitRole[] PlacementOrder = { UnitRole.Tank, UnitRole.Ranged, UnitRole.Melee };

    public static void Place(List<EnemySpawn> spawns, PlacementZoneConfig zones, System.Random rng)
    {
        var taken = new HashSet<Vector2Int>();

        foreach (var role in PlacementOrder)
        {
            foreach (var spawn in spawns.Where(s => s.definition.role == role))
            {
                var free = zones.CellsFor(role).Where(c => !taken.Contains(c)).ToList();
                if (free.Count == 0)
                {
                    Debug.LogError($"No free {role} cell for {spawn.definition.name}");
                    continue;
                }

                spawn.cell = free[rng.Next(free.Count)];
                taken.Add(spawn.cell);
            }
        }
    }
}