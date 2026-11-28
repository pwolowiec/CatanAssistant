using UnityEngine;

namespace ConstructionPlans
{
    public class ConstructionPlanSelector : MonoBehaviour 
    {       
        private ConstructionPlanSelectionCoordinator _constructionPlanSelectionCoordinator;
        public ConstructionPlan Plan;
        
        private void Start()
        {
            _constructionPlanSelectionCoordinator = FindObjectOfType<ConstructionPlanSelectionCoordinator>();
        }

        public void SelectStructure()
        {
            _constructionPlanSelectionCoordinator.SelectPlan(Plan);
        }
    }
}
