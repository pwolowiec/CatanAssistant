using System;

namespace Board
{
    [Serializable]
    public class ProtoHexState
    {
        public ProtoHexTerrain Terrain;
        public ProtoHexNumber Number;
        public BoardCoordinates Coordinates;
    }
}