using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class ShopStockChangeInfo : SalableInfo
    {
        public string? ShopId;
        public ItemStockInfo? OldItem;
        public ItemStockInfo? NewItem;

        public ShopStockChangeInfo()
        {
        }

        public ShopStockChangeInfo(ISalable salable, string shopId, ItemStockInformation? oldValue, ItemStockInformation? newValue)
            : base(salable)
        {
            this.ShopId = shopId;
            this.OldItem = oldValue != null ? new ItemStockInfo((ItemStockInformation)oldValue) : null;
            this.NewItem = newValue != null ? new ItemStockInfo((ItemStockInformation)newValue) : null;
        }
    }
}
