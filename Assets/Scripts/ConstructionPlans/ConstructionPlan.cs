using Players;
using Players.Structures;
using StructureAreas;
using Structures;
using UnityEngine;

namespace ConstructionPlans
{
    public abstract class ConstructionPlan : MonoBehaviour
    {
        private Structure _theStructure;
        public Structure TheStructure => _theStructure ?? (_theStructure = GetComponent<Structure>());

        protected PlayerStructureLimitChecker LimitChecker;

        protected Player ThePlayer;

        public bool StructureCanBeBuilt(Player player, StructureArea area)
        {
            ThePlayer = player;
            LimitChecker = ThePlayer.GetComponent<PlayerStructureLimitChecker>();
            return StructureCanBeBuilt(area);
        }

        protected abstract bool StructureCanBeBuilt(StructureArea area);
    }
}
