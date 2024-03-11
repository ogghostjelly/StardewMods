using System;
using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class ShopStockChangeInfo : SalableInfo
    {
        public readonly string ShopName;
        public readonly int OldStock;
        public readonly int NewStock;
        public readonly int OldPrice;
        public readonly int NewPrice;

        [JsonConstructor]
        public ShopStockChangeInfo(string name, string displayName, string shopName, int oldStock, int newStock, int oldPrice, int newPrice)
            : base(name, displayName)
        {
            this.ShopName = shopName;
            this.OldStock = oldStock;
            this.NewStock = newStock;
            this.OldPrice = oldPrice;
            this.NewPrice = newPrice;
        }

        public ShopStockChangeInfo(ISalable salable, Shop shop, int[] oldValue, int[] newValue)
            : this(
                  salable.Name,
                  salable.DisplayName,
                  shop.Name,
                  oldValue[1],
                  newValue[1],
                  oldValue[0],
                  newValue[0])
        {
        }
    }
}
