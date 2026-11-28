using System.Collections.Generic;
using Players;
using UnityEngine;

namespace Setup.Players
{
    public class PlayerSelectionCoordinator : MonoBehaviour
    {
        public SetupCoordinator TheSetupCoordinator;
        public ChildrenSwitcher TheChildrenSwitcher;
        public int MinNoOfPlayers;
        
        private readonly List<Player> _players = new List<Player>();
        
        public void Select(Player player)
        {
            _players.Add(player);
        }

        public int GetPlayerCount()
        {
            return _players.Count;
        }

        public void ResetSelecting()
        {
            _players.Clear();
            TheSetupCoordinator.SetPlayers(null);
            TheChildrenSwitcher.SwitchOnChildren();
        }

        public void TryToFinishSelecting()
        {
            if (ThereIsAnoughPlayers())
                FinishSelecting();
        }
        
        private bool ThereIsAnoughPlayers()
        {
            return _players != null && _players.Count >= MinNoOfPlayers;
        }

        private void FinishSelecting()
        {
            TheSetupCoordinator.SetPlayers(_players);
            TheChildrenSwitcher.SwitchOffChildren();
        }
    }
}
