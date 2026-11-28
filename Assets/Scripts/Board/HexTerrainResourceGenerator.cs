using System;
using UnityEngine;

namespace Board
{
    public class HexTerrainResourceGenerator : MonoBehaviour
    {
        public event Action<HexTerrain> Activated;
        
        private HexTerrain _terrain;
        private HexTerrainRobberCamp _robberCamp;

        private void Start()
        {
            _robberCamp = GetComponentInChildren<HexTerrainRobberCamp>();
            _terrain = GetComponentInChildren<HexTerrain>();

            GetComponentInParent<HexArea>().Activated += ActivateIfThereIsNoRobber;
        }

        private void ActivateIfThereIsNoRobber()
        {
            if(_robberCamp.IsEmpty)
                Activated?.Invoke(_terrain);
        }
    }
}
