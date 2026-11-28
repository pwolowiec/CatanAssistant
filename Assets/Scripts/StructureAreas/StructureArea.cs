using Players;
using Structures;
using UnityEngine;

namespace StructureAreas
{
    public abstract class StructureArea : MonoBehaviour
    {
        public Structure BuiltStructure { get; set; }

        public Player StructureOwner => BuiltStructure?.ThePlayer;

        public bool IsEmpty => BuiltStructure == null;

        public abstract bool HasAConnectionWith(Player player);
    }
}
