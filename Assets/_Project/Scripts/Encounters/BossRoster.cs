using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossStage
{
    public List<BossEncounter> candidates = new List<BossEncounter>();
}

[CreateAssetMenu(menuName = "Run/Boss Roster")]
public class BossRoster : ScriptableObject
{
    public List<BossStage> stages = new List<BossStage>(); // index = StageIndex
}