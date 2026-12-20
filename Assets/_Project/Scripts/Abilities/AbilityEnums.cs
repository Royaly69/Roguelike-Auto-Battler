public enum TriggerType
{
    BattleStart,
    OnAttackHit,   // owner's basic attack landed (not abilities)
    OnHit,         // owner dealt damage by any means
    OnDamaged,     // owner took damage
    OnKill,
    OnDeath,
    Cooldown       // fires automatically every N seconds
}

public enum TargetMode
{
    Self,
    TriggerTarget,  // the "other" unit in the event: victim for hit/kill, attacker for damaged, killer for death
    CurrentTarget,
    RandomEnemy,
    AllEnemies,
    LowestHPAlly
}