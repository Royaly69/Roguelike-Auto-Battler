using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class BossSelector
{
    public static BossEncounter Resolve(BossRoster roster, int runSeed, int stageIndex)
    {
        // Past the authored stages (freeplay): any boss may repeat
        if (stageIndex >= roster.stages.Count)
        {
            var all = roster.stages.SelectMany(s => s.candidates).Distinct().ToList();
            return all[NewRng(runSeed, stageIndex).Next(all.Count)];
        }

        // Replay earlier stages so the "used" set is rebuilt instead of stored
        var used = new HashSet<BossEncounter>();
        BossEncounter pick = null;

        for (int s = 0; s <= stageIndex; s++)
        {
            var candidates = roster.stages[s].candidates;
            var options = candidates.Where(b => !used.Contains(b)).ToList();
            if (options.Count == 0) options = candidates; // all used: allow a repeat

            pick = options[NewRng(runSeed, s).Next(options.Count)];
            used.Add(pick);
        }
        return pick;
    }

    static System.Random NewRng(int runSeed, int stage)
    {
        return new System.Random(unchecked(runSeed * 83492791 ^ stage * 19349663));
    }
}