using System.Collections.Generic;
using UnityEngine;

namespace Players.Resources
{
    //TODO: merge with PlayerToDashboardTileConnector
    public class PlayerToTileConnector : MonoBehaviour
    {
        public Transform TilesParent;
        
        private void Start()
        {
            FindObjectOfType<PlayerCoordinator>().PlayersChosen += AssignPlayersToTiles;
        }

        private void AssignPlayersToTiles(List<Player> players)
        {
            var tiles = TilesParent.GetComponentsInChildren<PlayerInfo>();

            for (var i = 0; i < players.Count; i++)
                tiles[i].ThePlayer = players[i];

            for (var i = players.Count; i < tiles.Length; i++)
                Destroy(tiles[i].gameObject);
        }
    }
}
