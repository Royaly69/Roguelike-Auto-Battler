using System;
using System.Collections.Generic;
using UnityEngine;

public enum RunPhase { Prep, Battle, RoundResult, Shop, RunOver }

public class RunManager : MonoBehaviour
{
    [Header("Run")]
    [SerializeField] int totalRounds = 18;
    [SerializeField] int bossEveryNRounds = 6;
    [SerializeField] int maxLives = 3;
    [SerializeField] int shopEveryNRounds = 1;   // 1 = after every win
    [SerializeField] bool shopAfterLoss = true;
    [Header("Randomization")]
    [SerializeField] bool useRandomSeed = true;  // false = fixedSeed is used for every run
    [SerializeField] int fixedSeed = 0;          // 0 = random each run

    [Header("Encounters")]
    [SerializeField] EncounterBudgetConfig budgetConfig;
    [SerializeField] PlacementZoneConfig zoneConfig;
    [SerializeField] List<UnitDefinition> enemyPool;
    [SerializeField] BossRoster bossRoster;
    [SerializeField] float bossScalePerStage = 0f; // 0 = bosses stay static

    public event Action<RunPhase> PhaseChanged;
    public event Action<int> LivesChanged;

    public RunPhase Phase { get; private set; }
    public int RoundIndex { get; private set; }
    public int Lives { get; private set; }
    public int RunSeed { get; private set; }
    public List<EnemySpawn> CurrentEnemies { get; private set; }

    public bool IsBossRound => (RoundIndex + 1) % bossEveryNRounds == 0;
    public int StageIndex => RoundIndex / bossEveryNRounds;

    EncounterGenerator generator;

    void Awake()
    {
        generator = new EncounterGenerator(budgetConfig, zoneConfig, enemyPool);
    }

    public void StartRun()
    {
        RunSeed = useRandomSeed ? (fixedSeed != 0 ? fixedSeed : Environment.TickCount) : fixedSeed;
        RoundIndex = 0;
        Lives = maxLives;
        LivesChanged?.Invoke(Lives);
        SetPhase(RunPhase.Prep);
    }

    public void StartBattle()
    {
        if (Phase != RunPhase.Prep) return;
        SetPhase(RunPhase.Battle);
    }

    // Combat calls this when one side is wiped out
    public void ReportBattleResult(bool playerWon)
    {
        if (Phase != RunPhase.Battle) return;
        SetPhase(RunPhase.RoundResult);

        if (playerWon)
        {
            RoundIndex++;
            if (RoundIndex >= totalRounds) { SetPhase(RunPhase.RunOver); return; }
        }
        else
        {
            Lives--;
            LivesChanged?.Invoke(Lives);
            if (Lives <= 0) { SetPhase(RunPhase.RunOver); return; }
        }

        SetPhase(ShouldOpenShop(playerWon) ? RunPhase.Shop : RunPhase.Prep);
    }

    public void LeaveShop()
    {
        if (Phase != RunPhase.Shop) return;
        SetPhase(RunPhase.Prep);
    }

    bool ShouldOpenShop(bool playerWon)
    {
        if (!playerWon) return shopAfterLoss;
        return RoundIndex % shopEveryNRounds == 0;
    }

    void BuildEncounter()
    {
        if (IsBossRound)
        {
            var boss = BossSelector.Resolve(bossRoster, RunSeed, StageIndex);
            CurrentEnemies = boss.CreateSpawns(1f + bossScalePerStage * StageIndex);
        }
        else
        {
            CurrentEnemies = generator.Generate(RunSeed, RoundIndex, StageIndex);
        }
    }

    void SetPhase(RunPhase next)
    {
        Phase = next;
        if (next == RunPhase.Prep) BuildEncounter(); // before the event, so listeners can read it
        PhaseChanged?.Invoke(next);
    }
}