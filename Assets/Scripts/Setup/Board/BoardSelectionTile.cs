using UnityEngine;

namespace Setup.Board
{
    public class BoardSelectionTile : MonoBehaviour 
    {
        public BoardSetupCoordinator TheCoordinator;
        public string BoardName;

        public void SelectBoard()
        {
            TheCoordinator.Select(BoardName);
        }
    }
}
