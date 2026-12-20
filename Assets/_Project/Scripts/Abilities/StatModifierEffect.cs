using UnityEngine;

[CreateAssetMenu(fileName = "StatModifier", menuName = "Game/Effects/Stat Modifier")]
public class StatModifierEffect : Effect
{
    public StatType stat;
    public ModifierType type;
    public float value;

    public override void Apply(EffectContext ctx, Unit target)
    {
        target.Stats.AddModifier(new StatModifier(stat, type, value, ctx.source));
    }
}