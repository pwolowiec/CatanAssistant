using System;
using UnityEngine;
using Utilities;

public class RollCoordinator : MonoBehaviour
{
    public event Action<int> DiceRolled;
    public EventDictionary<int> DiceRolledWithValue = new EventDictionary<int>();
    
    private TurnCoordinator _turnCoordinator;
    private bool _diceWereRolledThisTurn;
    
    public void AddDiceRoll(int value)
    {
        if(_diceWereRolledThisTurn)
            _turnCoordinator.StartNextTurn();
        _diceWereRolledThisTurn = true;
        
        DiceRolled?.Invoke(value);
    }
    
    private void Start()
    {
        _turnCoordinator = GetComponent<TurnCoordinator>();
        
        _turnCoordinator.NewTurnStarted += () => _diceWereRolledThisTurn = false;
        ConnectEventDictionaryToEvent();
    }

    private void ConnectEventDictionaryToEvent()
    {
        DiceRolled += value => DiceRolledWithValue[value]?.Invoke();
    }
}
