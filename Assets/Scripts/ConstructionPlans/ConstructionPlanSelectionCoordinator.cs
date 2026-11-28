using System;
using Construction;
using Structures;
using UnityEngine;
using Utilities;

namespace ConstructionPlans
{
    public class ConstructionPlanSelectionCoordinator : MonoBehaviour
    {
        public EventDictionary<StructureCategory, ConstructionPlan> PlanSelected 
            = new EventDictionary<StructureCategory, ConstructionPlan>(); // TODO
        public event Action PlanDeselected;

        private ConstructionPlan _selectedPlan;
        private ConstructionPlan SelectedPlan
        {
            get { return _selectedPlan; }
            set
            {
                PlanDeselected?.Invoke();

                if (_selectedPlan == value)
                    return;
                
                _selectedPlan = value;
                
                if (_selectedPlan != null)
                    PlanSelected[SelectedCategory]?.Invoke(value);
            }
        }

        private StructureCategory SelectedCategory => SelectedPlan.TheStructure.Category; // TODO - remove

        public void SelectPlan(ConstructionPlan constructionPlan)
        {
            SelectedPlan = constructionPlan;
        }

        private void DeselectPlan()
        {
            SelectedPlan = null;
        }

        private void Start()
        {
            GetComponent<TurnCoordinator>().NewTurnStarted += DeselectPlan;
            GetComponent<ConstructionCoordinator>().NewConstructionCompleted += DeselectPlan;
        }
    }
}
