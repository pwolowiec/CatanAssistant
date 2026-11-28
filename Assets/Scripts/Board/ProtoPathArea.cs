using System.Collections.Generic;
using StructureAreas;

namespace Board
{
    public class ProtoPathArea
    {
        public PathArea RealPathArea;
        public readonly BoardCoordinates Coordinates;
        
        public readonly HashSet<ProtoIntersectionArea> Intersections = new HashSet<ProtoIntersectionArea>();

        public ProtoPathArea(BoardCoordinates coordinates)
        {
            Coordinates = coordinates;
        }
    }
}
