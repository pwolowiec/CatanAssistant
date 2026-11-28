using StructureAreas;

namespace ConstructionPlans
{
    public abstract class IntersectionConstructionPlan : ConstructionPlan
    {
        protected IntersectionArea TheArea;

        protected override bool StructureCanBeBuilt(StructureArea area)
        {
            TheArea = (IntersectionArea) area;
            return CanBeBuilt();
        }

        protected abstract bool CanBeBuilt();
    }
}
