using StardewValley.Buildings;

namespace OGJTransactions.Framework.Models.Info
{
    public class BuildingInfo
    {
        public string BuildingType;

        public BuildingInfo()
        {
        }

        public BuildingInfo(Building building)
        {
            this.BuildingType = building.buildingType.Value;
        }

    }
}
