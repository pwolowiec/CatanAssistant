using Utilities;

namespace Panels
{
    public class AutomaticPositionAdjuster : PositionAdjuster
    {
        public Progressor TheProgressor;

        private void Start()
        {
            TheProgressor.ValueChanged += AdjustPosition;
        }
    }
}
