public class EffectContext
{
    public Battle battle;
    public Unit owner;     // who owns the ability
    public Unit other;     // see TargetMode.TriggerTarget
    public float amount;   // e.g. damage dealt, for "heal for % of damage" later
    public int depth;      // chain depth, used for the loop limit
    public object source;  // the ability, used as the modifier source
}