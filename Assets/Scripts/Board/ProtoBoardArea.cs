using System.Collections.Generic;
using System.Linq;
using Areas;

namespace Board
{
    public class ProtoBoardArea
    {
        public List<ProtoHexArea> Hexes;
        public List<ProtoIntersectionArea> Intersections;
        public List<ProtoPathArea> Paths;

        public Dictionary<BoardCoordinates, Plot> HexPlots;

        public void DoInstantiationFollowUp()
        {
            PropagateIntersectionConnections();
            PropagatePathConnections();
            SetHexPlots();
        }

        private void PropagateIntersectionConnections()
        {
            foreach (var intersection in Intersections)
            {
                intersection.RealIntersectionArea.Paths.AddRange(intersection.Paths.Select(path => path.RealPathArea));
                intersection.RealIntersectionArea.Hexes.AddRange(intersection.Hexes.Select(hex => hex.RealHexArea));
            }
        }

        private void PropagatePathConnections()
        {
            foreach (var path in Paths)
                path.RealPathArea.Intersections
                    .AddRange(path.Intersections.Select(intersection => intersection.RealIntersectionArea));
        }

        private void SetHexPlots()
        {
            HexPlots = Hexes.ToDictionary(
                h => h.Coordinates,
                h => h.RealHexArea.GetComponentInChildren<Plot>()
            );
        }
    }
}
