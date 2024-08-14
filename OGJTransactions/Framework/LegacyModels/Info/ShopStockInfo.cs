using System;
using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.LegacyModels.Info
{
    [Obsolete]
    public class ShopStockInfo : Models.Info.SalableInfo
    {
        public readonly string ShopName;
        public readonly int Stock;
        public readonly int Price;

        [JsonConstructor]
        public ShopStockInfo(string shopName, string name, string displayName, int stock, int price)
        {
            this.Name = name;
            this.DisplayName = displayName;

            this.ShopName = shopName;
            this.Stock = stock;
            this.Price = price;
        }

        public Models.Info.ShopStockInfo Migrate()
        {
            return new Models.Info.ShopStockInfo(
                this,
                new Models.Info.ItemStockInfo()
                {
                    Stock = Stock,
                    Price = Price,
                }
            );
        }
    }
}
