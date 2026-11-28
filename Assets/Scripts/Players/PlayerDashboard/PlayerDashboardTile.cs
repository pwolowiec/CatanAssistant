using UnityEngine;
using Utilities;

namespace Players.PlayerDashboard
{
    public class PlayerDashboardTile : MonoBehaviour
    {
        public ProgressorSwitch TheSwitch;
        
        public PlayerInfo ThePlayerInfo;
        public Player ThePlayer
        {
            get { return ThePlayerInfo.ThePlayer; }
            set { ThePlayerInfo.ThePlayer = value; }
        }

        public void Show()
        {
            TheSwitch.SwitchOn();
        }

        public void Hide()
        {
            TheSwitch.SwitchOff();
        }
    }
}
