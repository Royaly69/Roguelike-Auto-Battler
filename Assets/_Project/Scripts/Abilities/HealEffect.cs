using UnityEngine;

[CreateAssetMenu(fileName = "Heal", menuName = "Game/Effects/Heal")]
public class HealEffect : Effect
{
    public float flat = 10f;
    [Tooltip("Fraction of the target's Max HP (0.1 = 10%)")]
    public float percentOfMaxHP = 0f;
    [Tooltip("Fraction of the amount passed in ctx.amount (0.1 = 10%)")]
    public float percentOfDamage = 0f;

    public override void Apply(EffectContext ctx, Unit target)
    {
        target.Heal(flat + target.MaxHP * percentOfMaxHP+ctx.amount*percentOfDamage);
    }
}