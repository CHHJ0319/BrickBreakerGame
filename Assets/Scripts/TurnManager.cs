using UnityEngine;
using System;

public class TurnManager : MonoBehaviour
{
    public Turn.GamePhase CurrentPhase { get; private set; }

    public event Action<Turn.GamePhase> PhaseChanged;

    private void Start()
    {
        StartTurn();
    }

    public void StartTurn()
    {
        StartStandbyPhase();
    }

    public void StartStandbyPhase()
    {
        ChangePhase(Turn.GamePhase.Standby);
    }

    public void StartMainPhase()
    {
        ChangePhase(Turn.GamePhase.Main);
    }

    public void StartBattlePhase()
    {
        ChangePhase(Turn.GamePhase.Battle);
    }

    public void StartResultPhase()
    {
        ChangePhase(Turn.GamePhase.Result);
    }

    public void EndTurn()
    {
        StartTurn();
    }

    private void ChangePhase(Turn.GamePhase phase)
    {
        CurrentPhase = phase;

        PhaseChanged?.Invoke(CurrentPhase);
    }
}