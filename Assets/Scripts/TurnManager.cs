using UnityEngine;
using System;
using System.Collections;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    public Turn.GamePhase CurrentPhase { get; private set; }

    public event Action<Turn.GamePhase> PhaseChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartTurn()
    {
        StartCoroutine(TurnRoutine());
    }

    private IEnumerator TurnRoutine()
    {
        yield return StandbyPhaseRoutine();
        yield return MainPhaseRoutine();
        yield return BattlePhaseRoutine();
        yield return ResultPhaseRoutine();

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
        yield return null;
    }

    public void EndTurn()
    {
        StartTurn();
    }

    private void ChangePhase(Turn.GamePhase phase)
    {
        CurrentPhase = phase;
        Debug.Log(CurrentPhase);
        PhaseChanged?.Invoke(CurrentPhase);
    }
}