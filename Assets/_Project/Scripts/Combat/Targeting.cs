using System.Collections.Generic;

public static class Targeting
{
    public static Unit Nearest(Unit self, List<Unit> all)
    {
        Unit best = null;
        int bestDist = int.MaxValue;

        foreach (var u in all)
        {
            if (!u.IsAlive || u.Team == self.Team) continue;
            int d = self.Cell.DistanceTo(u.Cell);
            if (d < bestDist) { best = u; bestDist = d; }
        }
        return best;
    }

    public static List<Unit> Resolve(TargetMode mode, EffectContext ctx)
    {
        var result = new List<Unit>();
        var owner = ctx.owner;

        switch (mode)
        {
            case TargetMode.Self:
                result.Add(owner);
                break;

            case TargetMode.TriggerTarget:
                if (ctx.other != null && ctx.other.IsAlive) result.Add(ctx.other);
                break;

            case TargetMode.CurrentTarget:
                if (owner.Target != null && owner.Target.IsAlive) result.Add(owner.Target);
                break;

            case TargetMode.AllEnemies:
                foreach (var u in ctx.battle.Units)
                    if (u.IsAlive && u.Team != owner.Team) result.Add(u);
                break;

            case TargetMode.RandomEnemy:
                var enemies = new List<Unit>();
                foreach (var u in ctx.battle.Units)
                    if (u.IsAlive && u.Team != owner.Team) enemies.Add(u);
                if (enemies.Count > 0) result.Add(enemies[ctx.battle.Rng.Next(enemies.Count)]);
                break;

            case TargetMode.LowestHPAlly:
                Unit lowest = null;
                float lowestPct = float.MaxValue;
                foreach (var u in ctx.battle.Units)
                {
                    if (!u.IsAlive || u.Team != owner.Team) continue;
                    float pct = u.CurrentHP / u.MaxHP;
                    if (pct < lowestPct) { lowest = u; lowestPct = pct; }
                }
                if (lowest != null) result.Add(lowest);
                break;
        }
        return result;
    }
}