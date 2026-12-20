using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUnit", menuName = "Game/Unit Definition")]
public class UnitDefinition : ScriptableObject
{
    public string displayName;
    public UnitRole role;
    public Rarity rarity;
    public StatBlock baseStats = new StatBlock();
    public List<AbilityDefinition> abilities = new List<AbilityDefinition>();
    public float abilityMultiplier = 1f;
    public int itemSlots = 3;
    public UnitView viewPrefab;   // temporary: the visual recipe system can replace this later
    public float BaseAffordability => baseStats.maxHP * baseStats.attackDamage * baseStats.attackSpeed * abilityMultiplier;
}