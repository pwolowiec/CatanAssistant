using Areas;
using UnityEngine;
using Utilities;

namespace Board
{
    public class HexTerrainRobberController : MonoBehaviour
        // TODO: maybe raname
        // TODO: maybe move this component with robber camp to hex area
    {
        private RobberCoordinator _coordinator;
        private HexTerrainRobberCamp _camp;
        private AreaSelector _areaSelector;

        private bool CanMoveHere
        {
            set { _areaSelector.Selectable = value; }
        }
        
        private bool _initiallyHasRobber;

        public void InitiateRobberHere()
        {
            _initiallyHasRobber = true;
        }
        
        private void Awake()
        {
            Util.DisableUntilGameplay(this);
        }
        
        private void Start()
        {
            _coordinator = FindObjectOfType<RobberCoordinator>();
            _camp = GetComponentInChildren<HexTerrainRobberCamp>();
            _areaSelector = transform.parent.parent.GetComponent<AreaSelector>();

            _coordinator.RobberActivated += AllowMovement;
            _coordinator.RobberLeftCamp += DisallowMovement;
            _areaSelector.Selected += MoveRobberHere;
            
            if(_initiallyHasRobber)
                OccupyLocalCamp();
        }

        private void AllowMovement()
        {
            if (_camp.IsEmpty) CanMoveHere = true;
        }

        private void DisallowMovement()
        {
            CanMoveHere = false;
        }

        private void MoveRobberHere()
        {
            _coordinator.LeaveCurrentCamp();
            OccupyLocalCamp();
        }

        private void OccupyLocalCamp()
        {
            _camp.Occupy();
            _coordinator.RobberLeftCamp += LeaveCamp;
        }

        private void LeaveCamp()
        {
            _camp.Leave();
            _coordinator.RobberLeftCamp -= LeaveCamp;
        }
    }
}
