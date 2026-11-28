using System;
using System.Collections.Generic;
using System.Linq;
using Construction;
using StructureAreas;
using UnityEngine;
using Utilities;

namespace Players.LongestRoad
{
    // TODO: rework all of this
    public class LongestRoadCoordinator : MonoBehaviour
    {
        public const int LongestRoadPointValue = 2;
        private const int MinLongestRoadSize = 5;

        public EventDictionary<Player, int> LongestRoadCalculated = new EventDictionary<Player, int>();
        public event Action<Player> LongestRoadAwarded;

        private Player _currentLongestRoadPlayer;
        private List<Player> _players;
        private readonly Dictionary<Player, int> _roadLength = new Dictionary<Player, int>();
        
        private void Start()
        {
            GetComponent<PlayerCoordinator>().PlayersChosen += SetUpRoadLengthCalculating;
        }

        private void SetUpRoadLengthCalculating(List<Player> players)
        {
            _players = players;

            GetComponent<ConstructionCoordinator>().NewConstructionCompleted += UpdateLongestRoads;
        }

        private void UpdateLongestRoads()
        {
            _roadLength.Clear();
            foreach (var player in _players)
                _roadLength[player] = 0;

            CalculateLongestRoads();

            foreach (var pair in _roadLength)
                LongestRoadCalculated[pair.Key]?.Invoke(pair.Value);
            AwardLongestRoad();
        }

        private void CalculateLongestRoads()
        {
            var nonEmptyPaths = FindObjectsOfType<PathArea>()
                .Where(path => path.BuiltStructure != null)
                .ToList();

            foreach (var path in nonEmptyPaths)
                _roadLength[path.BuiltStructure.ThePlayer] =
                    Math.Max(_roadLength[path.BuiltStructure.ThePlayer], 
                        new RoadLengthCalculator().CalculateRoadLength(path));
        }

        private void AwardLongestRoad()
        {
            var length = _roadLength.Select(pair => pair.Value).Max();
            if (length < MinLongestRoadSize)
                return;

            var candidatePlayers = _roadLength.Where(pair => pair.Value == length).Select(pair => pair.Key).ToList();

            if (candidatePlayers.Count == 1)
                _currentLongestRoadPlayer = candidatePlayers.Single();
            else
            {
                if (!candidatePlayers.Contains(_currentLongestRoadPlayer))
                    _currentLongestRoadPlayer = null;
                if (_currentLongestRoadPlayer == null)
                    return;
            }

            LongestRoadAwarded?.Invoke(_currentLongestRoadPlayer);
        }
    }

    internal class RoadLengthCalculator
    {
        private readonly List<PathArea> _visited = new List<PathArea>();
        
        public int CalculateRoadLength(PathArea area)
        {
            var intersections = area.Intersections.ToList();
            return Math.Max(Dfs(area, intersections[0]), Dfs(area, intersections[1]));
        }
        
        private int Dfs(PathArea path, IntersectionArea startIntersection)
        {
            var endIntersection = path.Intersections.Single(inter => inter != startIntersection);
            if (endIntersection.BuiltStructure != null && 
                endIntersection.BuiltStructure.ThePlayer != path.BuiltStructure.ThePlayer)
                return 1;
            
            _visited.Add(path);

            var length = endIntersection.Paths
                             .Where(p => !_visited.Contains(p) &&
                                         p.BuiltStructure != null &&
                                         p.BuiltStructure.ThePlayer == path.BuiltStructure.ThePlayer)
                             .Select(p => Dfs(p, endIntersection))
                             .Concat(new[] {0})
                             .Max() + 1;
            
            _visited.Remove(path);
            return length;
        }
    }
}
