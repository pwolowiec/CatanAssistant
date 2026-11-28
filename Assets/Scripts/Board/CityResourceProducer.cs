using System.Collections.Generic;
using Players.Resources;

namespace Board
{
    public class CityResourceProducer : StructureResourceProducer
    {
        protected override IEnumerable<Resource> GetResourcesFrom(HexTerrain hexTerrain)
        {
            return new[] {hexTerrain.TheResource, hexTerrain.TheResource};
        }
    }
}
