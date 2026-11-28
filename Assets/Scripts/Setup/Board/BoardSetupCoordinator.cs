using Board;
using UnityEngine;
using UnityEngine.UI;

namespace Setup.Board
{
    public class BoardSetupCoordinator : MonoBehaviour
    {
        public SetupCoordinator TheSetupCoordinator;
        public BoardBuilder TheBoardBuilder;

        public Button DoneButton;
        private bool _boardIsSelected;

        public void Select(string boardName)
        {
            TheBoardBuilder.Build(boardName);
            
            _boardIsSelected = true;
            DoneButton.interactable = true;
        }
        
        public void TryToFinishSelecting()
        {
            if (_boardIsSelected)
                FinishSelecting();
        }
        
        private void FinishSelecting()
        {
            DoneButton.interactable = false;
            TheSetupCoordinator.MarkBoardSet();
        }
    }
}
