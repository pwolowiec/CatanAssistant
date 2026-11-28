using System.Collections.Generic;
using Gameplay;
using Players;
using UnityEngine;
using Utilities;

namespace Setup
{
    public class SetupCoordinator : MonoBehaviour
    {
        public GameplayStarter TheGameplayStarter;
        public PlayerCoordinator ThePlayerCoordinator;

        public Progressor TheProgressor;
        public float IntroDelay;
        
        private float _outroTime;

        private List<Player> _players;
        private bool _boardIsSet;

        private void Start()
        {
            _outroTime = TheProgressor.ProgressTime;
        }

        public void SetPlayers(List<Player> players)
        {
            _players = players;
            FinishSetupIfAppropriate();
        }

        // TODO: should there be more?
        public void MarkBoardSet()
        {
            _boardIsSet = true;
            FinishSetupIfAppropriate();
        }

        private void FinishSetupIfAppropriate()
        {
            if (NecessaryOptionsAreSelected())
                FinishSetup();
        }

        private bool NecessaryOptionsAreSelected()
        {
            return _players != null && _boardIsSet;
        }

        private void FinishSetup()
        {
            ThePlayerCoordinator.ChoosePlayers(_players);

            StartSetupOutro();
            Invoke(nameof(EndSetupOutro), _outroTime + IntroDelay);
        }

        private void StartSetupOutro()
        {
            TheProgressor.StartProgress();
        }

        private void EndSetupOutro()
        {
            gameObject.SetActive(false);
            TheGameplayStarter.StartGameplay();
        }
    }
}
