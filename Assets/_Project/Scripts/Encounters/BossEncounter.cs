using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Run/Boss Encounter")]
public class BossEncounter : ScriptableObject
{
    public List<EnemySpawn> spawns = new List<EnemySpawn>(); // authored cells, scales, items

    public List<EnemySpawn> CreateSpawns(float statScale = 1f)
    {
        return spawns.Select(s => new EnemySpawn
        {
            definition = s.definition,
            cell = s.cell,
            items = new List<ItemDefinition>(s.items),
            statScale = s.statScale * statScale
        }).ToList();
    }
}