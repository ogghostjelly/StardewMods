using Newtonsoft.Json;
using StardewValley.Buildings;

namespace OGJTransactions.Framework.Models
{
    public class BuildingInfo
    {
        public readonly string BuildingType;

        [JsonConstructor]
        public BuildingInfo(string buildingType)
        {
            this.BuildingType = buildingType;
        }

        public BuildingInfo(Building building)
            : this(building.buildingType) { }
    }
}
