using Players;
using UnityEngine;
using UnityEngine.UI;

namespace Setup.Players
{
    public class PlayerSelectionTile : MonoBehaviour, ISwitchable
    {
        public PlayerSelectionCoordinator TheCoordinator;
        public Text TheText;

        private PlayerInfo _playerInfo;
        private Player ThePlayer => _playerInfo.ThePlayer;

        private void Start()
        {
            _playerInfo = GetComponent<PlayerInfo>();
        }

        public void SelectPlayer()
        {
            TheCoordinator.Select(ThePlayer);
            TheText.text = GetNumber().ToString();
        }

        private int GetNumber()
        {
            return TheCoordinator.GetPlayerCount();
        }

        public void SwitchOn()
        {
            TheText.text = "";
        }

        public void SwitchOff()
        {
            // Do nothing. Exists to satisfy ISwitchable interface.
        }
    }
}
