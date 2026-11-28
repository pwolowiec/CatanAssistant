using System.Collections.Generic;
using UnityEngine;

namespace Players.PlayerDashboard
{
    //TODO: merge with PlayerToResourceTileConnector
    public class PlayerToDashboardTileConnector : MonoBehaviour
    {
        public PlayerCoordinator ThePlayerCoordinator;
        public Transform TilesParent;
        
        private void Start()
        {
            ThePlayerCoordinator.PlayersChosen += AssignPlayersToTiles;
        }

        private void AssignPlayersToTiles(List<Player> players)
        {
            var tiles = TilesParent.GetComponentsInChildren<PlayerDashboardTile>();

            for (var i = 0; i < players.Count; i++)
                tiles[i].ThePlayer = players[i];

            for (var i = 0; i < players.Count; i++)
            {
                ThePlayerCoordinator.PlayerSelected[players[i]] += tiles[i].Show;
                ThePlayerCoordinator.PlayerDeselected[players[i]] += tiles[i].Hide;
            }

            for (var i = players.Count; i < tiles.Length; i++)
                Destroy(tiles[i].gameObject);
        }
    }
}
