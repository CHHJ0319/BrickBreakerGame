using UnityEngine;
using System;
using System.Collections;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    public Turn.GamePhase CurrentPhase { get; private set; }

    public event Action<Turn.GamePhase> PhaseChanged;

    private int currentTurn;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Initialize()
    {
        currentTurn = 0;
    }

    public void StartTurn()
    {
        IncrementTurn();
        StartCoroutine(TurnRoutine());
    }

    public void EndTurn()
    {
        StartTurn();
    }

    private IEnumerator TurnRoutine()
    {
        yield return StandbyPhaseRoutine();
        yield return MainPhaseRoutine();
        yield return BattlePhaseRoutine();
        yield return ResultPhaseRoutine();
        yield return RewardPhaseRoutine();

        EndTurn();
    }

    private IEnumerator StandbyPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Standby);
        yield return ActorManager.Instance.UpdateBrickRows();
    }

    private IEnumerator MainPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Main);
        yield return new WaitUntil(() => ActorManager.Instance.IsBallLaunched);
    }

    private IEnumerator BattlePhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Battle);
        yield return new WaitUntil(() => ActorManager.Instance.AreAllBallsStopped());
    }

    private IEnumerator ResultPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Result);
        ActorManager.Instance.ReserveAllBalls();
        ActorManager.Instance.SetInputEnabled(false);
        yield return null;
    }

    private IEnumerator RewardPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Reward);

        UIManager.Instance.SetDimOverlay(true);
        UIManager.Instance.SetItemSelectionPanel(true);
        DataManager.Instance.InitializeRewardItems();
        yield return new WaitUntil(() => DataManager.Instance.IsRewardSelected);

        ActorManager.Instance.SetInputEnabled(true);
        UIManager.Instance.SetDimOverlay(false);
        UIManager.Instance.SetItemSelectionPanel(false);
    }

    private void ChangePhase(Turn.GamePhase phase)
    {
        CurrentPhase = phase;
        Debug.Log(CurrentPhase);
        PhaseChanged?.Invoke(CurrentPhase);
    }

    private void IncrementTurn()
    {
        currentTurn++;
        UIManager.Instance.UpdateTurnText(currentTurn);
    }
}