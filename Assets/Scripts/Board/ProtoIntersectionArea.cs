using System.Collections.Generic;
using StructureAreas;

namespace Board
{
    public class ProtoIntersectionArea
    {
        public IntersectionArea RealIntersectionArea;
        public readonly BoardCoordinates Coordinates;
        
        public readonly HashSet<ProtoPathArea> Paths = new HashSet<ProtoPathArea>();
        public readonly HashSet<ProtoHexArea> Hexes = new HashSet<ProtoHexArea>();
        
        public ProtoIntersectionArea(BoardCoordinates coordinates)
        {
            Coordinates = coordinates;
        }
    }
}
