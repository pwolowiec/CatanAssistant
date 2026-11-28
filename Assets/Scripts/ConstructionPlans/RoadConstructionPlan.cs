using Structures;

namespace ConstructionPlans
{
    public class RoadConstructionPlan : PathConstructionPlan
    {
        protected override bool CanBeBuilt()
        {
            return TheArea.IsEmpty &&
                   TheArea.HasAConnectionWith(ThePlayer) &&
                   PlayerHasAvailableRoads();
        }
        
        // TODO - remove type
        private bool PlayerHasAvailableRoads()
        {
            return LimitChecker.StructureIsAvailable(typeof(Road));
        }
    }
}
