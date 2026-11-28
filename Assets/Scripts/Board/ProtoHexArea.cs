namespace Board
{
    public class ProtoHexArea
    {
        public HexArea RealHexArea;
        public readonly BoardCoordinates Coordinates;
        
        public ProtoHexArea(BoardCoordinates coordinates)
        {
            Coordinates = coordinates;
        }
    }
}
