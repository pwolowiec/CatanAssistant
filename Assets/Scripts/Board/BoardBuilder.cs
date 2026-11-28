using UnityEngine;

namespace Board
{
    public class BoardBuilder : MonoBehaviour
    {
        public BoardAreaInstantiator TheBoardAreaInstantiator;
        
        private Transform BoardParent => TheBoardAreaInstantiator.TheParent;

        public void Build(string fileName)
        {
            DestroyPreviousBoard();
            
            var protoBoardState = BoardFileSystem.Load(fileName);
            
            var protoBoardArea = ProtoBoardAreaCreator.Create(protoBoardState.AllCoordinateses);
            TheBoardAreaInstantiator.Instantiate(protoBoardArea);
            protoBoardArea.DoInstantiationFollowUp();

            // TODO: protoBoardState.MakeConcrete(); or sth
            BoardStateInstantiator.Instantiate(protoBoardState, protoBoardArea.HexPlots);
        }

        private void DestroyPreviousBoard()
        {
            foreach (Transform child in BoardParent)
                Destroy(child.gameObject);
        }
    }
}
