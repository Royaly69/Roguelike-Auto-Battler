using UnityEngine;

[CreateAssetMenu(menuName = "Run/Encounter Budget")]
public class EncounterBudgetConfig : ScriptableObject
{
    public float baseBudget = 100f;
    public float perRound = 20f;
    public float stageMultiplier = 1.5f;

    public float GetBudget(int roundIndex, int stageIndex)
    {
        float linear = baseBudget + perRound * roundIndex;
        return linear * Mathf.Pow(stageMultiplier, stageIndex);
    }
}
