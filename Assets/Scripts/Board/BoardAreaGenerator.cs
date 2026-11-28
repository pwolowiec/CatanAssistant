using System.Linq;
using UnityEngine;

namespace Board
{
    public class BoardAreaGenerator : MonoBehaviour // TODO: tmp
    {      
        private void Start()
        {
            BoardFileSystem.Save("Vanilla34", GenerateVanilla34());
            BoardFileSystem.Save("Test", GenerateTest());
            
            Debug.Log("Boards generated");
        }
        
        private static ProtoBoardState GenerateVanilla34()
        {
            return new ProtoBoardState
            {
                HexStates = new[]
                {
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Forest,
                        Number = ProtoHexNumber.Value6,
                        Coordinates = new BoardCoordinates(3, 1)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Pasture,
                        Number = ProtoHexNumber.Value3,
                        Coordinates = new BoardCoordinates(4, 2)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Pasture,
                        Number = ProtoHexNumber.Value8,
                        Coordinates = new BoardCoordinates(5, 3)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Fields,
                        Number = ProtoHexNumber.Value2,
                        Coordinates = new BoardCoordinates(2, 1)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Mountains,
                        Number = ProtoHexNumber.Value4,
                        Coordinates = new BoardCoordinates(3, 2)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Fields,
                        Number = ProtoHexNumber.Value5,
                        Coordinates = new BoardCoordinates(4, 3)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Forest,
                        Number = ProtoHexNumber.Value10,
                        Coordinates = new BoardCoordinates(5, 4)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Forest,
                        Number = ProtoHexNumber.Value5,
                        Coordinates = new BoardCoordinates(1, 1)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Hills,
                        Number = ProtoHexNumber.Value9,
                        Coordinates = new BoardCoordinates(2, 2)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Desert,
                        Number = ProtoHexNumber.Empty,
                        Coordinates = new BoardCoordinates(3, 3)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Mountains,
                        Number = ProtoHexNumber.Value6,
                        Coordinates = new BoardCoordinates(4, 4)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Fields,
                        Number = ProtoHexNumber.Value9,
                        Coordinates = new BoardCoordinates(5, 5)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Fields,
                        Number = ProtoHexNumber.Value10,
                        Coordinates = new BoardCoordinates(1, 2)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Mountains,
                        Number = ProtoHexNumber.Value11,
                        Coordinates = new BoardCoordinates(2, 3)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Forest,
                        Number = ProtoHexNumber.Value3,
                        Coordinates = new BoardCoordinates(3, 4)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Pasture,
                        Number = ProtoHexNumber.Value12,
                        Coordinates = new BoardCoordinates(4, 5)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Hills,
                        Number = ProtoHexNumber.Value8,
                        Coordinates = new BoardCoordinates(1, 3)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Pasture,
                        Number = ProtoHexNumber.Value4,
                        Coordinates = new BoardCoordinates(2, 4)
                    },
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Hills,
                        Number = ProtoHexNumber.Value11,
                        Coordinates = new BoardCoordinates(3, 5)
                    }
                }.ToList(),
                
                RobberCoordinates = new BoardCoordinates(3, 3)
            };
        }

        private static ProtoBoardState GenerateTest()
        {
            return new ProtoBoardState
            {
                HexStates = new[]
                {
                    new ProtoHexState
                    {
                        Terrain = ProtoHexTerrain.Forest,
                        Number = ProtoHexNumber.Value6,
                        Coordinates = new BoardCoordinates(1, 1)
                    }
                }.ToList(),
                
                RobberCoordinates = new BoardCoordinates(1, 1)
            };
        }
    }
}
