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
        StartCoroutine(StandbyPhaseRoutine());
    }

    public IEnumerator StandbyPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Standby);
        yield return ActorManager.Instance.UpdateBrickRows();
        StartCoroutine(MainPhaseRoutine());
    }

    public IEnumerator MainPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Main);
        yield return null;
    }

    public IEnumerator BattlePhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Battle);
        yield return null;
    }

    public IEnumerator ResultPhaseRoutine()
    {
        ChangePhase(Turn.GamePhase.Result);
        EndTurn();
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