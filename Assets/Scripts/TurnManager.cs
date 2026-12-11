using UnityEngine;
using System;
using System.Collections;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    public Turn.GamePhase CurrentPhase { get; private set; }

    public event Action<Turn.GamePhase> PhaseChanged;

    private bool isBallLaunched;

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

    public void OnBallLaunched()
    {
        isBallLaunched = true;
    }

    private IEnumerator TurnRoutine()
    {
        yield return StandbyPhaseRoutine();
        yield return MainPhaseRoutine();
        yield return BattlePhaseRoutine();
        //yield return ResultPhaseRoutine();

        //EndTurn();
    }

    private IEnumerator StandbyPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Standby);
        yield return ActorManager.Instance.UpdateBrickRows();
    }

    private IEnumerator MainPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Main);

        isBallLaunched = false;
        yield return new WaitUntil(() => isBallLaunched);
    }

    private IEnumerator BattlePhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Battle);
        yield return null;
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