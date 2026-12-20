using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EncounterGenerator
{
    const int MinUnits = 2, MaxUnits = 8;
    const float MinStatScale = 0.6f, MaxStatScale = 2.5f;
    const float RoleRepeatPenalty = 0.5f; // each same-role pick halves that role's weight

    readonly EncounterBudgetConfig budgetConfig;
    readonly List<UnitDefinition> pool;
    readonly PlacementZoneConfig zones;

    public EncounterGenerator(EncounterBudgetConfig budgetConfig, PlacementZoneConfig zones, List<UnitDefinition> pool)
    {
        this.budgetConfig = budgetConfig;
        this.zones = zones;
        this.pool = pool;

        // Raising MaxUnits later fails loudly here instead of silently misplacing units
        foreach (UnitRole role in System.Enum.GetValues(typeof(UnitRole)))
            if (zones.CellsFor(role).Count() < MaxUnits)
                Debug.LogError($"{role} zone holds fewer cells than MaxUnits ({MaxUnits})");
    }

    public List<EnemySpawn> Generate(int runSeed, int roundIndex, int stageIndex)
    {
        var rng = new System.Random(unchecked(runSeed * 73856093 ^ roundIndex * 19349663));
        float budget = budgetConfig.GetBudget(roundIndex, stageIndex);

        var picks = new List<UnitDefinition>();
        int count = rng.Next(MinUnits, MaxUnits + 1);
        for (int i = 0; i < count; i++) picks.Add(PickUnit(rng, picks));

        float statScale = SolveStatScale(budget, picks);
        for (int guard = 0; guard < MaxUnits; guard++)
        {
            if (statScale < MinStatScale && picks.Count > MinUnits)
                picks.Remove(picks.OrderByDescending(u => u.BaseAffordability).First());
            else if (statScale > MaxStatScale && picks.Count < MaxUnits)
                picks.Add(PickUnit(rng, picks));
            else break;

            statScale = SolveStatScale(budget, picks);
        }
        statScale = Mathf.Clamp(statScale, MinStatScale, MaxStatScale);

        var spawns = picks.Select(u => new EnemySpawn { definition = u, statScale = statScale }).ToList();
        EncounterPlacer.Place(spawns, zones, rng);
        return spawns;
    }

    static float SolveStatScale(float budget, List<UnitDefinition> picks)
    {
        float totalBase = picks.Sum(u => u.BaseAffordability);
        return Mathf.Sqrt(budget / totalBase); // power = budget / totalBase
    }

    UnitDefinition PickUnit(System.Random rng, List<UnitDefinition> picks)
    {
        var roles = (UnitRole[])System.Enum.GetValues(typeof(UnitRole));
        var weights = new float[roles.Length];
        float total = 0f;

        for (int i = 0; i < roles.Length; i++)
        {
            if (!pool.Any(u => u.role == roles[i])) continue;
            int already = picks.Count(u => u.role == roles[i]);
            weights[i] = Mathf.Pow(RoleRepeatPenalty, already);
            total += weights[i];
        }

        double roll = rng.NextDouble() * total;
        int chosen = -1;
        for (int i = 0; i < roles.Length; i++)
        {
            if (weights[i] <= 0f) continue;
            chosen = i; // fallback = last valid role
            roll -= weights[i];
            if (roll <= 0.0) break;
        }

        var candidates = pool.Where(u => u.role == roles[chosen]).ToList();
        return candidates[rng.Next(candidates.Count)];
    }
}