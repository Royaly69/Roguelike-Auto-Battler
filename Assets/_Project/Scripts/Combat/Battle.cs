using System;
using System.Collections.Generic;

public class Battle
{
    public const float AttackLeeway = 1f;
    public const int MaxChainDepth = 5;

    public BattleGrid Grid { get; }
    public IReadOnlyList<Unit> Units => units;
    public bool IsOver { get; private set; }
    public Random Rng { get; } = new Random();   // one place for randomness, so it can be seeded later

    public event Action<Unit> OnUnitSpawned;
    public event Action<Unit, GridPos, GridPos, float> OnUnitMoved;
    public event Action<Unit, Unit> OnAttack;
    public event Action<Unit, Unit, float> OnDamaged;
    public event Action<Unit, Unit> OnUnitDied;
    public event Action<Unit, AbilityDefinition> OnAbilityTriggered;
    public event Action<Team?> OnBattleEnded;

    private readonly List<Unit> units = new List<Unit>();

    public Battle(int width, int height)
    {
        Grid = new BattleGrid(width, height);
    }

    public Unit Spawn(UnitDefinition def, Team team, GridPos cell, IEnumerable<ItemDefinition> items = null, float statScale = 1f)
    {
        if (!Grid.IsFree(cell)) return null;

        var unit = new Unit(def, team, cell, statScale);
        foreach (var ability in def.abilities)
            if (ability != null) unit.Abilities.Add(ability, def);

        if (items != null)
            foreach (var item in items)
                if (!unit.Equip(item)) UnityEngine.Debug.LogWarning($"{def.displayName}: could not equip {item?.displayName} (slots full?)");

        Grid.Place(unit, cell);
        units.Add(unit);
        OnUnitSpawned?.Invoke(unit);
        return unit;
    }

    // Call once after all units are spawned
    public void Begin()
    {
        foreach (var u in units.ToArray())
            Fire(TriggerType.BattleStart, u, null, 0f, 0);
    }

    public void NotifyAbility(Unit owner, AbilityDefinition ability) => OnAbilityTriggered?.Invoke(owner, ability);

    public void Tick(float dt)
    {
        if (IsOver) return;

        for (int i = 0; i < units.Count; i++)
        {
            var u = units[i];
            if (!u.IsAlive) continue;

            TickUnit(u, dt);
            if (CheckEnd()) return;
        }
    }

    private void TickUnit(Unit u, float dt)
    {
        u.Abilities.Tick(this, dt);
        if (!u.IsAlive) return;

        if (u.AttackCooldown > 0f) u.AttackCooldown -= dt;

        if (u.MoveTimeRemaining > 0f)
        {
            u.MoveTimeRemaining = Math.Max(0f, u.MoveTimeRemaining - dt);
            return;
        }

        if (u.Target == null || !u.Target.IsAlive)
        {
            u.Target = Targeting.Nearest(u, units);
            u.IsEngaged = false;
            if (u.Target == null) return;
        }

        float range = u.Stats.GetFinal(StatType.AttackRange);
        if (u.IsEngaged) range += AttackLeeway;

        if (u.Cell.DistanceTo(u.Target.Cell) <= range)
        {
            if (u.AttackCooldown <= 0f) Attack(u);
        }
        else
        {
            u.IsEngaged = false;
            TryStep(u);
        }
    }

    private void Attack(Unit u)
    {
        u.IsEngaged = true;
        OnAttack?.Invoke(u, u.Target);
        DealDamage(u, u.Target, u.Stats.GetFinal(StatType.AttackDamage), true, 0);

        float speed = Math.Max(u.Stats.GetFinal(StatType.AttackSpeed), 0.01f);
        u.AttackCooldown = 1f / speed;
    }

    // Every hit in the game goes through here
    public void DealDamage(Unit source, Unit target, float amount, bool isAttack = false, int depth = 0)
    {
        if (!target.IsAlive) return;

        float armor = Math.Max(target.Stats.GetFinal(StatType.Armor), -50f);
        float final = amount * 100f / (100f + armor);

        target.ApplyDamage(final);
        OnDamaged?.Invoke(target, source, final);

        // Lifesteal: heal the source for a fraction of the damage it dealt
        float lifesteal = source.Stats.GetFinal(StatType.Lifesteal);
        if (lifesteal > 0f) source.Heal(final * lifesteal);

        if (isAttack) Fire(TriggerType.OnAttackHit, source, target, final, depth);
        Fire(TriggerType.OnHit, source, target, final, depth);
        Fire(TriggerType.OnDamaged, target, source, final, depth);

        if (!target.IsAlive) Kill(target, source, depth);
    }

    private void Kill(Unit dead, Unit killer, int depth)
    {
        if (dead.DeathHandled) return;   // a chained effect may have already killed it
        dead.DeathHandled = true;

        Grid.Clear(dead.Cell);
        OnUnitDied?.Invoke(dead, killer);

        if (killer != null) Fire(TriggerType.OnKill, killer, dead, 0f, depth);
        Fire(TriggerType.OnDeath, dead, killer, 0f, depth);
    }

    private void Fire(TriggerType trigger, Unit owner, Unit other, float amount, int depth)
    {
        if (depth > MaxChainDepth) return;
        if (!owner.IsAlive && trigger != TriggerType.OnDeath) return;
        owner.Abilities.Handle(this, trigger, other, amount, depth);
    }

    private void TryStep(Unit u)
    {
        float range = u.Stats.GetFinal(StatType.AttackRange);
        if (!Pathfinding.TryGetNextStep(Grid, u.Cell, u.Target.Cell, range, out var bestCell)) return;

        GridPos from = u.Cell;
        Grid.Clear(from);
        Grid.Place(u, bestCell);
        u.Cell = bestCell;

        u.MoveTimeRemaining = 1f / Math.Max(u.Stats.GetFinal(StatType.MoveSpeed), 0.01f);
        OnUnitMoved?.Invoke(u, from, bestCell, u.MoveTimeRemaining);
    }

    private static int Score(GridPos a, GridPos b)
    {
        int dx = a.x - b.x, dy = a.y - b.y;
        int cheb = Math.Max(Math.Abs(dx), Math.Abs(dy));
        return cheb * 10000 + dx * dx + dy * dy;
    }

    private bool CheckEnd()
    {
        bool playerAlive = false, enemyAlive = false;
        foreach (var u in units)
        {
            if (!u.IsAlive) continue;
            if (u.Team == Team.Player) playerAlive = true; else enemyAlive = true;
        }

        if (playerAlive && enemyAlive) return false;

        IsOver = true;
        Team? winner = playerAlive ? Team.Player : enemyAlive ? Team.Enemy : (Team?)null;
        OnBattleEnded?.Invoke(winner);
        return true;
    }
}