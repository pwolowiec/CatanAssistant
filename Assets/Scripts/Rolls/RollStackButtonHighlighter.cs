using UnityEngine;
using Utilities;

namespace Rolls
{
    public class RollStackButtonHighlighter : MonoBehaviour
    {
        public RollCoordinator TheRollCoordinator;

        private Highlighter _highlighter;
        private int _expectedRollValue;

        private void Start()
        {
            _highlighter = GetComponent<Highlighter>();
            _expectedRollValue = GetComponent<NameValueFinder>().GetValue();
        
            TheRollCoordinator.DiceRolled += HighlightIfAppropriate;
        }
    
        private void HighlightIfAppropriate(int value)
        {
            if(value == _expectedRollValue)
                _highlighter.Highlight();
            else
                _highlighter.StopHighlighting();
        }
    }
}
