using System.Collections.Generic;
using System.Linq;
using Players;
using UnityEngine;

namespace StructureAreas
{
    public class PathArea : StructureArea
    {
        [HideInInspector]
        public List<IntersectionArea> Intersections = new List<IntersectionArea>();
        public List<PathArea> NeighbourPaths
        {
            get
            {
                return Intersections
                    .SelectMany(intersection => intersection.Paths)
                    .Where(path => path != this)
                    .ToList();
            }
        }

        public override bool HasAConnectionWith(Player player)
        {
            return Intersections.Any(intersection => intersection.StructureOwner == player ||
                                                     intersection.IsEmpty && intersection.HasAConnectionWith(player));
        }
    }
}
