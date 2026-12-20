using System.Collections.Generic;

public class AbilityRunner
{
    private class Entry
    {
        public AbilityDefinition ability;
        public object source;
        public float cooldown;
    }

    private readonly Unit owner;
    private readonly List<Entry> entries = new List<Entry>();

    public AbilityRunner(Unit owner) { this.owner = owner; }

    public void Add(AbilityDefinition ability, object source)
    {
        entries.Add(new Entry { ability = ability, source = source, cooldown = ability.cooldown });
    }

    // Removes the abilities AND any stat modifiers they applied, in one call
    public void RemoveFromSource(object source)
    {
        for (int i = entries.Count - 1; i >= 0; i--)
        {
            if (entries[i].source != source) continue;
            owner.Stats.RemoveModifiersFromSource(entries[i]);
            entries.RemoveAt(i);
        }
    }

    public void Handle(Battle battle, TriggerType trigger, Unit other, float amount, int depth)
    {
        foreach (var e in entries)
        {
            if (e.ability.trigger == trigger) Execute(battle, e, other, amount, depth);
        }
    }

    public void Tick(Battle battle, float dt)
    {
        foreach (var e in entries)
        {
            if (e.ability.trigger != TriggerType.Cooldown) continue;

            e.cooldown -= dt;
            if (e.cooldown > 0f) continue;

            if (Execute(battle, e, null, 0f, 0)) e.cooldown = e.ability.cooldown;
        }
    }

    // Returns true if the cast attempt was "used up" (so a cooldown should restart)
    private bool Execute(Battle battle, Entry e, Unit other, float amount, int depth)
    {
        var a = e.ability;

        if (a.ownerHpBelow < 1f && owner.CurrentHP / owner.MaxHP > a.ownerHpBelow) return false;
        if (a.chance < 1f && battle.Rng.NextDouble() > a.chance) return true;

        var ctx = new EffectContext
        {
            battle = battle,
            owner = owner,
            other = other,
            amount = amount,
            depth = depth,
            source = e
        };

        var targets = Targeting.Resolve(a.targetMode, ctx);
        if (targets.Count == 0) return false;

        battle.NotifyAbility(owner, a);
        foreach (var effect in a.effects)
            foreach (var t in targets)
                effect.Apply(ctx, t);

        return true;
    }
}