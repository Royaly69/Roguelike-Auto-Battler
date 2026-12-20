using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Game/Ability")]
public class AbilityDefinition : ScriptableObject
{
    public string displayName;
    public TriggerType trigger;

    [Tooltip("Seconds between casts. Only used by the Cooldown trigger.")]
    public float cooldown = 8f;

    [Range(0f, 1f)] public float chance = 1f;

    [Range(0f, 1f), Tooltip("Only fires while owner HP% is at or below this. 1 = always.")]
    public float ownerHpBelow = 1f;

    [Tooltip("The mode in which the ability targets its effect.")]
    public TargetMode targetMode;
    public List<Effect> effects = new List<Effect>();
    [TextArea] public string description;
}