using StructureAreas;

namespace ConstructionPlans
{
    public abstract class PathConstructionPlan : ConstructionPlan
    {
        protected PathArea TheArea;

        protected override bool StructureCanBeBuilt(StructureArea area)
        {
            TheArea = (PathArea) area;
            return CanBeBuilt();
        }

        protected abstract bool CanBeBuilt();
    }
}
