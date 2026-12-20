using System;
using UnityEngine;

[Serializable]
public class StatBlock
{
    public float maxHP = 100f;
    public float attackDamage = 10f;
    public float attackSpeed = 1f;   // Attacks per second
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public float armor = 0f;
    public float lifesteal = 0f;   // fraction of damage dealt returned as healing (0.1 = 10%)

    public float Get(StatType type)
    {
        switch (type)
        {
            case StatType.MaxHP: return maxHP;
            case StatType.AttackDamage: return attackDamage;
            case StatType.AttackSpeed: return attackSpeed;
            case StatType.MoveSpeed: return moveSpeed;
            case StatType.AttackRange: return attackRange;
            case StatType.Armor: return armor;
            case StatType.Lifesteal: return lifesteal;
            default: return 0f;
        }
    }
}