using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemySpawn
{
    public UnitDefinition definition;
    public Vector2Int cell;   // enemy side is y 6-11
    public List<ItemDefinition> items = new List<ItemDefinition>();
    public float statScale = 1f; // multiplies hp and damage; 1 = unscaled
}

// The enemy side of a battle. Hand-authored now; the procedural generator will output this same shape.
[Serializable]
public class EncounterData
{
    public List<EnemySpawn> enemies = new List<EnemySpawn>();
}