using Newtonsoft.Json;

namespace OGJTransactions.Framework.Models.Info
{
    public class ShopStockInfo
    {
        public SalableInfo salable;
        public ItemStockInfo item;

        [JsonIgnore]
        public int Price => this.item.Price;
        [JsonIgnore]
        public int Stock => this.item.Stock;
        [JsonIgnore]
        public string? DisplayName => this.salable.DisplayName;

        public ShopStockInfo(SalableInfo salable, ItemStockInfo item)
        {
            this.salable = salable;
            this.item = item;
        }
    }
}
