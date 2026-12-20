using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Phase { Preparation, Combat, Result, Shop, RunOver }

public class GameFlow : MonoBehaviour
{
    [Serializable]
    public class StartingUnit
    {
        public UnitDefinition definition;
        public List<ItemDefinition> items = new List<ItemDefinition>();
    }

    [Header("References")]
    [SerializeField] private RunManager runManager;
    [SerializeField] private BattleRunner battleRunner;
    [SerializeField] private BoardView boardView;
    [SerializeField] private BoardInput boardInput;
    [SerializeField] private ItemInput itemInput;
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private GameObject startButton;
    [SerializeField] private TooltipController tooltips;

    [Header("Rules")]
    private int playerZoneHeight => (battleRunner.gridHeight/2);
    [SerializeField] private int deployCap = 3;
    [SerializeField] private int inventorySize = 9;

    [Header("Test data (roster and items stay hand-authored until their systems exist)")]
    [SerializeField] private List<StartingUnit> startingRoster = new List<StartingUnit>();
    [SerializeField] private List<ItemDefinition> startingInventory = new List<ItemDefinition>();
    [SerializeField] private float resultDelay = 2f;

    // One shared instance, refilled each round, so TooltipController's reference stays valid
    private readonly EncounterData encounter = new EncounterData();

    private BoardState board;
    public LoadoutState loadout { get; private set; }
    private Phase phase;

    //Shop system
    [SerializeField] private ShopConfig shopConfig;
    [SerializeField] private SellBox sellBox;
    private ShopState shop;
    public ShopState Shop => shop;
    private void Start()
    {
        board = new BoardState(battleRunner.GridWidth, playerZoneHeight, deployCap);
        loadout = new LoadoutState(inventorySize);
        shop = new ShopState(shopConfig, loadout, board);
        loadout.DiscardAllowed = false;   // selling replaces discard

        foreach (var s in startingRoster)
        {
            if (s.definition == null) continue;
            if (!board.AddToBench(new RosterUnit(s.definition, s.items)))
                Debug.LogWarning($"Bench is full, could not add {s.definition.displayName}");
        }

        foreach (var item in startingInventory)
        {
            if (item != null && !loadout.TryAddToInventory(item))
                Debug.LogWarning($"Inventory full, could not add {item.displayName}");
        }

        boardView.Init(board, battleRunner.GridHeight, loadout);
        inventoryView.Init(loadout);
        boardInput.Init(board);
        itemInput.Init(board, loadout);
        sellBox.Init(shop, itemInput);
        tooltips.Init(board, loadout, encounter);

        battleRunner.OnBattleFinished += HandleBattleFinished;
        runManager.PhaseChanged += HandlePhaseChanged;

        runManager.StartRun();   // fires Prep, which builds the first encounter
    }

    private void OnDestroy()
    {
        if (battleRunner != null) battleRunner.OnBattleFinished -= HandleBattleFinished;
        if (runManager != null) runManager.PhaseChanged -= HandlePhaseChanged;
    }

    // Hook this to the Start button's OnClick
    public void OnStartPressed()
    {
        if (phase != Phase.Preparation) return;
        if (board.DeployedCount == 0) { Debug.Log("Deploy at least one unit first"); return; }

        phase = Phase.Combat;
        runManager.StartBattle();
        loadout.Locked = true;
        boardView.SetCombat(true);
        boardInput.enabled = false;
        itemInput.enabled = false;
        startButton.SetActive(false);

        battleRunner.StartBattle(board, encounter);
    }

    private void HandleBattleFinished(Team? winner)
    {
        phase = Phase.Result;
        bool playerWon = winner == Team.Player;   // a draw counts as a loss
        Debug.Log(winner.HasValue ? $"Battle over: {winner.Value} wins" : "Battle over: draw");
        StartCoroutine(FinishRound(playerWon));
    }

    private IEnumerator FinishRound(bool playerWon)
    {
        yield return new WaitForSeconds(resultDelay);
        battleRunner.Clear();
        shop.PayRoundIncome();
        runManager.ReportBattleResult(playerWon);   // fires the next phase immediately
    }

    private void HandlePhaseChanged(RunPhase next)
    {
        sellBox.gameObject.SetActive(next == RunPhase.Shop);
        switch (next)
        {
            case RunPhase.Prep:
                encounter.enemies.Clear();
                encounter.enemies.AddRange(runManager.CurrentEnemies);
                boardView.ShowEncounter(encounter);
                EnterPhase(Phase.Preparation, true);
                break;

            case RunPhase.Shop:
                boardView.ShowEncounter(null);   // clear the beaten enemies' previews
                EnterPhase(Phase.Shop, false);
                shop.Open(runManager.RunSeed, runManager.RoundIndex, runManager.StageIndex);

                break;

            case RunPhase.RunOver:
                boardView.ShowEncounter(null);
                EnterPhase(Phase.RunOver, false);
                boardInput.enabled = false;
                itemInput.enabled = false;
                break;
        }
    }
    public void OnLeaveShopPressed() { if (phase == Phase.Shop) runManager.LeaveShop(); }
    private void EnterPhase(Phase newPhase, bool showStart)
    {
        phase = newPhase;
        loadout.Locked = false;
        boardView.SetCombat(false);
        boardInput.enabled = true;
        itemInput.enabled = true;
        startButton.SetActive(showStart);
    }

    // Placeholder readout until real UI exists
    private void OnGUI()
    {
        if (board == null || runManager == null) return;

        string boss = runManager.IsBossRound ? "  BOSS" : "";
        GUI.Label(new Rect(10, 35, 400, 25), $"Round {runManager.RoundIndex + 1}{boss}   Lives: {runManager.Lives}");

        switch (phase)
        {
            case Phase.Preparation:
                GUI.Label(new Rect(10, 10, 300, 25), $"Deployed: {board.DeployedCount} / {board.DeployCap}");
                break;

            case Phase.Shop:
                GUI.Label(new Rect(10, 10, 300, 25), "Shop (Unity UI)");
                break;

            case Phase.RunOver:
                GUI.Label(new Rect(10, 10, 300, 25), "Run over (Unity UI)");
                break;
        }
        GUI.Label(new Rect(10, 60, 300, 25), $"Gold: {shop.Wallet.Gold}");
    }

}
