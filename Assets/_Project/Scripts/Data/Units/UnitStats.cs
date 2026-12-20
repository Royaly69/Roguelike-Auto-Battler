using System;
using System.Collections.Generic;

public class UnitStats
{
    private readonly StatBlock baseStats;
    private readonly float statScale;
    private readonly List<StatModifier> modifiers = new List<StatModifier>();

    public event Action<StatType> OnStatChanged;

    public UnitStats(StatBlock baseStats, float statScale = 1f)
    {
        this.baseStats = baseStats;
        this.statScale = statScale;
    }
    private float ScaledBase(StatType stat)
    {
        float value = baseStats.Get(stat);
        return (stat == StatType.MaxHP || stat == StatType.AttackDamage) ? value * statScale : value;
    }

    public float GetFinal(StatType stat)
    {
        float flat = 0f;
        float percentAdd = 0f;
        float percentMult = 1f;

        foreach (var m in modifiers)
        {
            if (m.stat != stat) continue;
            switch (m.type)
            {
                case ModifierType.Flat: flat += m.value; break;
                case ModifierType.PercentAdd: percentAdd += m.value; break;
                case ModifierType.PercentMult: percentMult *= m.value; break;
            }
        }

        return (ScaledBase(stat) + flat) * (1f + percentAdd) * percentMult;
    }

    public void AddModifier(StatModifier mod)
    {
        modifiers.Add(mod);
        OnStatChanged?.Invoke(mod.stat);
    }

    public void RemoveModifiersFromSource(object source)
    {
        var changed = new HashSet<StatType>();
        for (int i = modifiers.Count - 1; i >= 0; i--)
        {
            if (modifiers[i].source == source)
            {
                changed.Add(modifiers[i].stat);
                modifiers.RemoveAt(i);
            }
        }
        foreach (var stat in changed) OnStatChanged?.Invoke(stat);
    }
}
