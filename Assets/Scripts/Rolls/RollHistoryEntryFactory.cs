using Players;
using UnityEngine;

namespace Rolls
{
    public class RollHistoryEntryFactory : MonoBehaviour
    {
        public RollCoordinator TheRollCoordinator;
        public PlayerCoordinator ThePlayerCoordinator;
    
        public RollHistoryEntry EntryPrefab;
        public Transform EntriesParent;

        private float _entryHeight;

        private void Start()
        {
            _entryHeight = EntryPrefab.GetComponent<RectTransform>().rect.height;
        
            TheRollCoordinator.DiceRolled += CreateNewEntry;
        }

        private void CreateNewEntry(int value)
        {
            var entry = Instantiate(EntryPrefab, EntriesParent.position, Quaternion.identity, EntriesParent);
            entry.SetNumber(value);
            entry.SetPlayerColor(ThePlayerCoordinator.CurrentPlayer.TheColor);
            
            TheRollCoordinator.DiceRolled += _ => MoveEntry(entry.transform);
        }

        private void MoveEntry(Transform t)
        {
            t.localPosition += Vector3.down * _entryHeight;
        }
    }
}
