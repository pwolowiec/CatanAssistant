using System;

namespace Board
{
    [Serializable]
    public class BoardCoordinates
    {
        public readonly int Up, Dn;

        public BoardCoordinates(int up, int dn)
        {
            Up = up;
            Dn = dn;
        }

        private bool Equals(BoardCoordinates other)
        {
            return other.Up.Equals(Up) && other.Dn.Equals(Dn);
        }
        
        public override bool Equals(object o)
        {
            return Equals(o as BoardCoordinates);
        }

        public override int GetHashCode()
        {
            return Up.GetHashCode() ^ Dn.GetHashCode();
        }

        public static BoardCoordinates operator +(BoardCoordinates a, BoardCoordinates b)
        {
            return new BoardCoordinates(a.Up + b.Up, a.Dn + b.Dn);
        }
        
        public static BoardCoordinates operator +(BoardCoordinates a, int x)
        {
            return new BoardCoordinates(a.Up + x, a.Dn + x);
        }
        
        public static BoardCoordinates operator /(BoardCoordinates a, int x)
        {
            return new BoardCoordinates(a.Up / x, a.Dn / x);
        }
    }
}
