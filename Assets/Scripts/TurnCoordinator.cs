using System;
using UnityEngine;

public class TurnCoordinator : MonoBehaviour
{
    public event Action NewTurnStarted;
    public int TurnNumber { get; private set; }

    public void StartNextTurn()
    {
        TurnNumber++;
        NewTurnStarted?.Invoke();
    }
}
