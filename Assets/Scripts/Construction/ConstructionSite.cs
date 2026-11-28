using System;
using Areas;
using ConstructionPlans;
using Players;
using StructureAreas;
using Structures;
using UnityEngine;
using Utilities;

namespace Construction
{
    public abstract class ConstructionSite : MonoBehaviour
    {
        protected abstract StructureCategory Category { get; }
        
        public event Action StructurePlanned;
        public event Action StructurePlanCanceled;

        private Structure BuiltStructure
        {
            get { return _area.BuiltStructure; }
            set { _area.BuiltStructure = value; }
        }

        private Structure _plannedStructure;
        private Structure PlannedStructure
        {
            get { return _plannedStructure; }
            set
            {
                _plannedStructure = value;
                if(value == null)
                    StructurePlanCanceled?.Invoke();
                else
                    StructurePlanned?.Invoke();
            }
        }
        
        private PlayerCoordinator _playerCoordinator;
        private ConstructionPlanSelectionCoordinator _constructionPlanSelectionCoordinator;
        private ConstructionCoordinator _constructionCoordinator;
        private StructureArea _area;
        private Plot _structurePlot;

        protected void Start()
        {
            _playerCoordinator = FindObjectOfType<PlayerCoordinator>();
            _constructionPlanSelectionCoordinator = FindObjectOfType<ConstructionPlanSelectionCoordinator>();
            _constructionCoordinator = FindObjectOfType<ConstructionCoordinator>();
            _area = GetComponent<StructureArea>();
            _structurePlot = GetComponentInChildren<Plot>();
            
            _constructionPlanSelectionCoordinator.PlanSelected[Category] += GetReadyToBuildIfAppropriate;
            _constructionPlanSelectionCoordinator.PlanDeselected += AbandonBuildingPlans;

            GetComponent<AreaSelector>().Selected += BuildPlannedStructure;
        }

        private void GetReadyToBuildIfAppropriate(ConstructionPlan constructionPlan)
        {
            if (constructionPlan.StructureCanBeBuilt(_playerCoordinator.CurrentPlayer, _area))
                GetReadyToBuild(constructionPlan.TheStructure);
        }

        private void GetReadyToBuild(Structure structure)
        {
            PlannedStructure = structure;
        }

        private void AbandonBuildingPlans()
        {
            PlannedStructure = null;
        }

        private void BuildPlannedStructure()
        {
            if (PlannedStructure == null)
                throw new ConstructionException();
            
            if (BuiltStructure != null)
                Destroy(BuiltStructure);

            BuiltStructure = InstantiateStructure();
                
            _constructionCoordinator.MarkNewConstructionCompleted();
        }

        private Structure InstantiateStructure()
        {
            var structure = Instantiate(PlannedStructure, _structurePlot);
            structure.ThePlayer = _playerCoordinator.CurrentPlayer;
            
            return structure;
        }
    }
}
