using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleRunner : MonoBehaviour
{
    [Header("Arena")]
    [SerializeField] public int gridWidth = 10;
    [SerializeField] public int gridHeight = 12;   // player side y 0-5, enemy side y 6-11
    [SerializeField] private GridSpace gridSpace;

    [Header("Units")]
    [SerializeField] private UnitView unitPrefab;
    [SerializeField] private Color playerColor = new Color(0.3f, 0.6f, 1f);
    [SerializeField] private Color enemyColor = new Color(1f, 0.35f, 0.3f);

    public int GridWidth => gridWidth;
    public int GridHeight => gridHeight;
    public event Action<Team?> OnBattleFinished;

    private Battle battle;
    private readonly List<UnitView> views = new List<UnitView>();

    public void StartBattle(BoardState board, EncounterData encounter)
    {
        Clear();

        battle = new Battle(gridWidth, gridHeight);
        battle.OnUnitSpawned += HandleSpawned;
        battle.OnBattleEnded += winner => OnBattleFinished?.Invoke(winner);
        battle.OnAbilityTriggered += (unit, ability) =>
            Debug.Log($"{unit.Definition.displayName} triggered {ability.displayName}");

        foreach (var kv in board.Deployed())
            battle.Spawn(kv.Value.Definition, Team.Player, kv.Key, kv.Value.EquippedItems());

        foreach (var e in encounter.enemies)
        {
            var unit = battle.Spawn(e.definition, Team.Enemy, new GridPos(e.cell.x, e.cell.y), e.items, e.statScale);
            if (unit == null) Debug.LogWarning($"Enemy spawn failed at {e.cell}: cell blocked or out of bounds");
        }

        battle.Begin();
    }

    // Removes leftover unit views and drops the finished battle
    public void Clear()
    {
        foreach (var v in views)
            if (v != null) Destroy(v.gameObject);
        views.Clear();
        battle = null;
    }

    private void Update()
    {
        if (battle != null) battle.Tick(Time.deltaTime);
    }

    private void HandleSpawned(Unit unit)
    {
        var prefab = unit.Definition.viewPrefab != null ? unit.Definition.viewPrefab : unitPrefab;
        var view = Instantiate(prefab);
        view.Init(battle, unit, gridSpace, unit.Team == Team.Player ? playerColor : enemyColor);
        views.Add(view);
    }
    public Unit PickUnit(Camera cam, Vector2 screenPoint, float radiusPixels)
    {
        Unit best = null;
        float bestDist = radiusPixels;

        foreach (var v in views)
        {
            if (v == null || !v.Unit.IsAlive) continue;

            Vector3 sp = cam.WorldToScreenPoint(v.transform.position);
            if (sp.z < 0f) continue;   // behind the camera

            float d = Vector2.Distance(screenPoint, sp);
            if (d < bestDist) { best = v.Unit; bestDist = d; }
        }
        return best;
    }
}