using Players;
using Players.Structures;
using UnityEngine;

namespace Structures
{
    public abstract class Structure : MonoBehaviour
    {
        public abstract StructureCategory Category { get; }
        
        private PlayerInfo _playerInfo;
        public Player ThePlayer
        {
            get { return _playerInfo.ThePlayer; }
            set { _playerInfo.ThePlayer = value; }
        }

        private PlayerStructureMultiCounter _structureMultiCounter;
        
        private void Awake()
        {
            _playerInfo = GetComponent<PlayerInfo>();
        }
        
        private void Start()
        {
            _structureMultiCounter = ThePlayer.GetComponent<PlayerStructureMultiCounter>();
            _structureMultiCounter[GetType()]++;
        }

        private void OnDestroy()
        {
            _structureMultiCounter[GetType()]--;
        }
    }
}
