namespace Panels
{
    // this class exists to distinguish PositionAdjuster from AutomaticPositionAdjuster
    // it deliberately does nothing
    public class SimplePositionAdjuster : PositionAdjuster
    {
        public new void AdjustPosition(float x)
        {
            base.AdjustPosition(x);
        }
    }
}
