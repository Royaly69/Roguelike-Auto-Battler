using UnityEngine;

[CreateAssetMenu(fileName = "Damage", menuName = "Game/Effects/Damage")]
public class DamageEffect : Effect
{
    public float flat = 0f;
    [Tooltip("Fraction of the owner's Attack Damage added on top (0.5 = +50%)")]
    public float attackDamageRatio = 0f;

    public override void Apply(EffectContext ctx, Unit target)
    {
        float amount = flat + ctx.owner.Stats.GetFinal(StatType.AttackDamage) * attackDamageRatio;
        ctx.battle.DealDamage(ctx.owner, target, amount, false, ctx.depth + 1);
    }
}