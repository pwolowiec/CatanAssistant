using StructureAreas;
using Structures;
using UnityEngine;
using Utilities;

namespace Board
{
    public class IntersectionResourceProxy : MonoBehaviour
    {
        private IntersectionArea _area;
        private Structure TheStructure => _area.BuiltStructure;

        private void Awake()
        {
            Util.DisableUntilGameplay(this);
        }

        private void Start()
        {
            _area = GetComponent<IntersectionArea>();
            ConnectToResourceGenerators();
        }

        private void ConnectToResourceGenerators()
        {
            foreach (var hexArea in _area.Hexes)
                ConnectTo(hexArea.GetComponentInChildren<HexTerrainResourceGenerator>());
        }

        private void ConnectTo(HexTerrainResourceGenerator generator)
        {
            generator.Activated += ProduceResource;
        }

        private void ProduceResource(HexTerrain hexTerrain)
        {
            TheStructure?.GetComponent<StructureResourceProducer>().ProduceResourcesFrom(hexTerrain);
        }
    }
}
