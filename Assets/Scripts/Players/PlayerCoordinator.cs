using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities;

namespace Players
{
    public class PlayerCoordinator : MonoBehaviour
    {
        public event Action<List<Player>> PlayersChosen;
        public EventDictionary<Player> PlayerSelected = new EventDictionary<Player>();
        public EventDictionary<Player> PlayerDeselected = new EventDictionary<Player>();

        public Player CurrentPlayer => _players[CurrentPlayerIndex];
        
        private List<Player> _players;
        private int NoOfPlayers => _players.Count;
        
        private int _currentPlayerIndex;
        private int CurrentPlayerIndex
        {
            get { return _currentPlayerIndex; }
            set { _currentPlayerIndex = value % NoOfPlayers; }
        }
        
        public void ChoosePlayers(List<Player> players)
        {
            _players = players;
            CurrentPlayerIndex = 0;
            
            PlayersChosen?.Invoke(_players);
        }
        
        private void Start()
        {
            GetComponent<TurnCoordinator>().NewTurnStarted += ChangePlayer;
        }
        
        private void ChangePlayer()
        {
            PlayerDeselected[CurrentPlayer]?.Invoke();
            CurrentPlayerIndex++;
            PlayerSelected[CurrentPlayer]?.Invoke();
        }
    }
}
