using UnityEngine;

public enum ModifierType { Flat, PercentAdd, PercentMult }

public class StatModifier
{
    public StatType stat;
    public ModifierType type;
    public float value;      // Flat: +10 | PercentAdd: 0.2 = +20% | PercentMult: 1.5 = x1.5
    public object source;    // the item/buff that applied this

    public StatModifier(StatType stat, ModifierType type, float value, object source)
    {
        this.stat = stat;
        this.type = type;
        this.value = value;
        this.source = source;
    }
}
