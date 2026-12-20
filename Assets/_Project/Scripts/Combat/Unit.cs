using System;
using System.Collections.Generic;

public class Unit
{
    public UnitDefinition Definition { get; }
    public UnitStats Stats { get; }
    public Team Team { get; }
    public GridPos Cell { get; set; }

    public float CurrentHP { get; private set; }
    public float MaxHP => Stats.GetFinal(StatType.MaxHP);
    public bool IsAlive => CurrentHP > 0f;

    public Unit Target { get; set; }
    public bool IsEngaged { get; set; }
    public float AttackCooldown { get; set; }
    public float MoveTimeRemaining { get; set; }

    public AbilityRunner Abilities { get; }
    public bool DeathHandled { get; set; }

    public event Action OnHealthChanged;

    private float lastMaxHP;

    public List<EquippedItem> Equipped { get; } = new List<EquippedItem>();

    public Unit(UnitDefinition def, Team team, GridPos cell, float statScale = 1f)
    {
        Definition = def;
        Team = team;
        Cell = cell;
        Stats = new UnitStats(def.baseStats, statScale);
        lastMaxHP = Stats.GetFinal(StatType.MaxHP);
        CurrentHP = lastMaxHP;
        Stats.OnStatChanged += HandleStatChanged;
        Abilities = new AbilityRunner(this);
    }

    private void HandleStatChanged(StatType stat)
    {
        if (stat != StatType.MaxHP) return;

        float newMax = Stats.GetFinal(StatType.MaxHP);
        float delta = newMax - lastMaxHP;
        lastMaxHP = newMax;

        if (delta > 0f) CurrentHP += delta;
        else CurrentHP = Math.Min(CurrentHP, newMax);

        OnHealthChanged?.Invoke();
    }

    public void ApplyDamage(float amount)
    {
        CurrentHP = Math.Max(0f, CurrentHP - amount);
        OnHealthChanged?.Invoke();
    }
    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
        OnHealthChanged?.Invoke();
    }

    public bool Equip(ItemDefinition item)
    {
        if (item == null) return false;

        var equipped = new EquippedItem(item);
        Equipped.Add(equipped);

        foreach (var b in item.statBonuses)
            Stats.AddModifier(new StatModifier(b.stat, b.type, b.value, equipped));

        foreach (var ability in item.abilities)
            if (ability != null) Abilities.Add(ability, equipped);

        return true;
    }
    public void Unequip(EquippedItem equipped)
    {
        if (!Equipped.Remove(equipped)) return;
        Stats.RemoveModifiersFromSource(equipped);
        Abilities.RemoveFromSource(equipped);
    }
}