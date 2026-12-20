using System;
using UnityEngine;

[Serializable]
public class StatBonus
{
    public StatType stat;
    public ModifierType type;
    [Tooltip("Flat: +10 | PercentAdd: 0.2 = +20% | PercentMult: 1.5 = x1.5")]
    public float value;
}