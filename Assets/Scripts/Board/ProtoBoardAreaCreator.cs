using System.Collections.Generic;
using System.Linq;

namespace Board
{
    public class ProtoBoardAreaCreator
    {
        private static readonly List<BoardCoordinates> NaighbourCoordinatesOffsets = new List<BoardCoordinates>
        {
            new BoardCoordinates( 1,  0),
            new BoardCoordinates( 1,  1),
            new BoardCoordinates( 0,  1),
            new BoardCoordinates(-1,  0),
            new BoardCoordinates(-1, -1),
            new BoardCoordinates( 0, -1)
        };
        private static readonly int NaighboursCount = NaighbourCoordinatesOffsets.Count;
        
        private readonly List<BoardCoordinates> _allHexCoordinateses;
        
        private readonly Dictionary<BoardCoordinates, ProtoHexArea> _hexes = new Dictionary<BoardCoordinates, ProtoHexArea>();
        private readonly Dictionary<BoardCoordinates, ProtoIntersectionArea> _intersections = new Dictionary<BoardCoordinates, ProtoIntersectionArea>();
        private readonly Dictionary<BoardCoordinates, ProtoPathArea> _paths = new Dictionary<BoardCoordinates, ProtoPathArea>();

        public static ProtoBoardArea Create(List<BoardCoordinates> allCoordinateses)
        {
            return new ProtoBoardAreaCreator(allCoordinateses).Create();
        }
        
        private ProtoBoardAreaCreator(List<BoardCoordinates> allHexCoordinateses)
        {
            _allHexCoordinateses = allHexCoordinateses;
        }

        private ProtoBoardArea Create()
        {
            AddHexes();
            AddPaths();
            AddAndConnectIntersections();

            return ComposeProtoBoardArea();
        }
        
        private void AddHexes()
        {
            foreach (var coordinates in _allHexCoordinateses)
                _hexes[coordinates] = new ProtoHexArea(coordinates);
        }

        private void AddPaths()
        {
            foreach (var coordinates in _allHexCoordinateses)
                AddPathsAround(coordinates);
        }

        private void AddPathsAround(BoardCoordinates coordinates)
        {
            foreach (var naighbourCoordinates in NaighbourCoordinates(coordinates))
                AddPath(coordinates + naighbourCoordinates);
        }
        
        private void AddPath(BoardCoordinates coordinates)
        {
            if (!_paths.ContainsKey(coordinates))
                _paths[coordinates] = new ProtoPathArea(coordinates);
        }
        
        private void AddAndConnectIntersections()
        {
            foreach (var coordinates in _allHexCoordinateses)
                AddAndConnectIntersectionsAround(coordinates);
        }

        private void AddAndConnectIntersectionsAround(BoardCoordinates hexCoordinates)
        {
            foreach (var naighbourPair in NaighbourCoordinatesPairs(hexCoordinates))
                AddAndConnectIntersection(new[] {hexCoordinates, naighbourPair.A, naighbourPair.B});
        }
        
        private void AddAndConnectIntersection(IReadOnlyList<BoardCoordinates> coordinates)
        {
            var intersection = AddIntersection(coordinates[0] + coordinates[1] + coordinates[2]);

            ConnectIntersectionWithHexes(coordinates, intersection);
            ConnectIntersectionWithPaths(coordinates, intersection);
        }

        private ProtoIntersectionArea AddIntersection(BoardCoordinates coordinates)
        {
            if (!_intersections.ContainsKey(coordinates))
                _intersections[coordinates] = new ProtoIntersectionArea(coordinates);
            
            return _intersections[coordinates];
        }

        private void ConnectIntersectionWithHexes(IEnumerable<BoardCoordinates> coordinates, ProtoIntersectionArea intersection)
        {
            foreach (var hexCoordinates in coordinates)
                if (_hexes.ContainsKey(hexCoordinates))
                    ConnectIntersectionAndHex(_hexes[hexCoordinates], intersection);
        }

        private static void ConnectIntersectionAndHex(ProtoHexArea hex, ProtoIntersectionArea intersection)
        {
            intersection.Hexes.Add(hex);
        }

        private void ConnectIntersectionWithPaths(IReadOnlyList<BoardCoordinates> coordinates, ProtoIntersectionArea intersection)
        {
            foreach (var pathCoordinates in PathsBetweenTiles(coordinates))
                if (_paths.ContainsKey(pathCoordinates))
                    ConnectIntersectionAndPath(_paths[pathCoordinates], intersection);
        }

        private static IEnumerable<BoardCoordinates> PathsBetweenTiles(IReadOnlyList<BoardCoordinates> coordinates)
        {
            yield return coordinates[0] + coordinates[1];
            yield return coordinates[1] + coordinates[2];
            yield return coordinates[2] + coordinates[0];
        }

        private static void ConnectIntersectionAndPath(ProtoPathArea path, ProtoIntersectionArea intersection)
        {
            path.Intersections.Add(intersection);
            intersection.Paths.Add(path);
        }
        
        private static IEnumerable<BoardCoordinates> NaighbourCoordinates(BoardCoordinates coordinates)
        {
            return NaighbourCoordinatesOffsets.Select(offset => coordinates + offset);
        }
        
        private static IEnumerable<MapCoordinatesPair> NaighbourCoordinatesPairs(BoardCoordinates tileCoordinates)
        {
            var naighbours = NaighbourCoordinates(tileCoordinates).ToList();
            var shiftedNaighbours = ShiftList(naighbours);

            for (var i = 0; i < NaighboursCount; i++)
                yield return new MapCoordinatesPair { A = naighbours[i], B = shiftedNaighbours[i]};
        }

        private class MapCoordinatesPair{ public BoardCoordinates A, B; }

        private static List<BoardCoordinates> ShiftList(IReadOnlyCollection<BoardCoordinates> naighbours)
        {
            return naighbours.Skip(1).Concat(new[] {naighbours.First()}).ToList();
        }
        
        private ProtoBoardArea ComposeProtoBoardArea()
        {
            return new ProtoBoardArea
            {
                Hexes = _hexes.Values.ToList(),
                Intersections = _intersections.Values.ToList(),
                Paths = _paths.Values.ToList()
            };
        }
    }
}
