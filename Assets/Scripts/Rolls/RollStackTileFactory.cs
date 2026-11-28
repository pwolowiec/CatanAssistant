using Players;
using UnityEngine;
using Utilities;

namespace Rolls
{
    public class RollStackTileFactory : MonoBehaviour 
    {
        public RollCoordinator TheRollCoordinator;
        public PlayerCoordinator ThePlayerCoordinator;
        
        public RollStack RollStack;
        public HeightRescaler HeightRescaler;
    
        public RollStackTile TilePrefab;
        public Transform TilesParent;

        private int _tilesCount;
        private int TilesCount
        {
            get { return _tilesCount; }
            set
            {
                _tilesCount = value;
                HeightRescaler.RescaleToInclude(value);
            }
        }

        private void Start()
        {
            var value = GetComponent<NameValueFinder>().GetValue();
            TheRollCoordinator.DiceRolledWithValue[value] += CreateNewTile;
        }
        
        private void CreateNewTile()
        {
            var tile = Instantiate(TilePrefab, TilesParent.position, Quaternion.identity, TilesParent);
            MoveTile(tile.GetComponent<RectTransform>());
        
            tile.SetPlayerColor(ThePlayerCoordinator.CurrentPlayer.TheColor);
        
            TheRollCoordinator.DiceRolled += _ => tile.MakeOlder();

            TilesCount++;
        }

        private void MoveTile(RectTransform rectTransform)
        {
            var position = Vector2.up * TilesCount;
            rectTransform.anchorMin = position;
            rectTransform.anchorMax = position + Vector2.one;
        }
    }
}
