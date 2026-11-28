using Areas;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Construction.GUI
{
    public class ConstructionSiteHighlighter : MonoBehaviour
    {
        public Image HighlightImage;
        private AreaSelector _areaSelector;
        
        private void Awake()
        {
            Util.DisableUntilGameplay(this);
        }
        
        private void Start()
        {
            _areaSelector = GetComponent<AreaSelector>();
            
            var constructionSite = GetComponent<ConstructionSite>();
            constructionSite.StructurePlanned += () => SetSiteHighlight(true);
            constructionSite.StructurePlanCanceled += () => SetSiteHighlight(false);
        }
        
        private void SetSiteHighlight(bool on)
        {
            HighlightImage.enabled = on;
            _areaSelector.Selectable = on;
        }
    }
}
