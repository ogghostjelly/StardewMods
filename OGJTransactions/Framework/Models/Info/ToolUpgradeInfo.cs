using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class ToolUpgradeInfo : ItemInfo
    {
        public ToolUpgradeInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ToolUpgradeInfo(string name, int stack, int quality) : base(name, stack, quality)
        {
        }
    }
}
