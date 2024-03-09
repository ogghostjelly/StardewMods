using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models
{
    public class ShippingBinItemInfo : ItemInfo
    {
        public ShippingBinItemInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ShippingBinItemInfo(string name, int stack, int quality) : base(name, stack, quality)
        {
        }
    }
}
