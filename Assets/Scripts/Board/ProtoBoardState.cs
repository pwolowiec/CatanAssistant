using System;
using System.Collections.Generic;
using System.Linq;

namespace Board
{
    [Serializable]
    public class ProtoBoardState
    {
        public List<ProtoHexState> HexStates = new List<ProtoHexState>();
        public BoardCoordinates RobberCoordinates;

        public List<BoardCoordinates> AllCoordinateses => HexStates.Select(state => state.Coordinates).ToList();
    }
}
