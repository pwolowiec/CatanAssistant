using System.Collections.Generic;
using System.Linq;
using Board;
using Players;
using UnityEngine;

namespace StructureAreas
{
    public class IntersectionArea : StructureArea
    {
        [HideInInspector]
        public readonly List<PathArea> Paths = new List<PathArea>(); // TODO: HashSet... or not
        [HideInInspector]
        public readonly List<HexArea> Hexes = new List<HexArea>();
        
        public IEnumerable<IntersectionArea> NeighbourIntersections
        {
            get
            {
                return Paths
                    .SelectMany(path => path.Intersections)
                    .Where(intersection => intersection != this)
                    .ToList();
            }
        }

        public override bool HasAConnectionWith(Player player)
        {
            return Paths.Any(area => area.StructureOwner == player);
        }
    }
}
