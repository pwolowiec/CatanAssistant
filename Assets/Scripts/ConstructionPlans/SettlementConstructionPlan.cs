using System.Linq;
using Players.Structures;
using Structures;
using Utilities;

namespace ConstructionPlans
{
    public class SettlementConstructionPlan : IntersectionConstructionPlan
    {
        private Counter SettlementCounter => 
            ThePlayer.GetComponent<PlayerStructureMultiCounter>()[typeof(Settlement)]; // TODO - remove
        private Counter CitiesCounter => 
            ThePlayer.GetComponent<PlayerStructureMultiCounter>()[typeof(City)]; // TODO - remove
        
        protected override bool CanBeBuilt()
        {
            return TheArea.IsEmpty &&
                   NeighbourIntersectionConstructionSitesAreEmpty() &&
                   (PlayerHasLessThan2Settlements() && PlayerHasNoCities() || // TODO - this can be improved
                    PlayerHasAvailableSettlement() && TheArea.HasAConnectionWith(ThePlayer));
        }

        private bool NeighbourIntersectionConstructionSitesAreEmpty()
        {
            return TheArea.NeighbourIntersections.All(intersection => intersection.IsEmpty);
        }

        // TODO - remove magic number
        private bool PlayerHasLessThan2Settlements()
        {
            return SettlementCounter.Value < 2;
        }
        
        private bool PlayerHasNoCities()
        {
            return CitiesCounter.Value == 0;
        }
        
        private bool PlayerHasAvailableSettlement()
        {
            return LimitChecker.StructureIsAvailable(typeof(Settlement));
        }
    }
}
