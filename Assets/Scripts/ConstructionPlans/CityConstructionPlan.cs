using Structures;

namespace ConstructionPlans
{
    public class CityConstructionPlan : IntersectionConstructionPlan
    {
        protected override bool CanBeBuilt()
        {
            return AreaContainsPlayersSettlement() &&
                   PlayerHasAvailableCity();
        }

        private bool AreaContainsPlayersSettlement()
        {
            return TheArea.StructureOwner == ThePlayer &&
                   TheArea.BuiltStructure is Settlement;
        }

        private bool PlayerHasAvailableCity()
        {
            return LimitChecker.StructureIsAvailable(typeof(City));
        }
    }
}
