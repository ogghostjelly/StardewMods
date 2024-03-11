using System;
using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class ShopStockInfo : SalableInfo
    {
        public readonly string ShopName;
        public readonly int Stock;
        public readonly int Price;

        [JsonConstructor]
        public ShopStockInfo(string shopName, string name, string displayName, int stock, int price)
            : base (name, displayName)
        {
            this.ShopName = shopName;
            this.Stock = stock;
            this.Price = price;
        }

        public ShopStockInfo(Shop shop, ISalable salable, int[] value)
            : this(shop.Name, salable.Name, salable.DisplayName, value[1], value[0])
        {
        }
    }
}
