using System.Collections.Generic;
using Newtonsoft.Json;
using StardewValley;
using StardewValley.GameData.Shops;

namespace OGJTransactions.Framework.Models.Info
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class ItemStockInfo
    {
        public int Price;
        public int Stock;
        public string? TradeItem;
        public int? TradeItemCount;
        public LimitedStockMode LimitedStockMode;
        public string? SyncedKey;
        public SalableInfo? ItemToSyncStack;
        public StackDrawType? StackDrawType;
        public List<string>? ActionsOnPurchase;

        public ItemStockInfo()
        {
        }

        public ItemStockInfo(ItemStockInformation stock)
        {
            this.Price = stock.Price;
            this.Stock = stock.Stock;
            this.TradeItem = stock.TradeItem;
            this.TradeItemCount = stock.TradeItemCount;
            this.LimitedStockMode = stock.LimitedStockMode;
            this.SyncedKey = stock.SyncedKey;
            this.ItemToSyncStack = stock.ItemToSyncStack != null ? new SalableInfo(stock.ItemToSyncStack) : null;
            this.StackDrawType = stock.StackDrawType;
            this.ActionsOnPurchase = stock.ActionsOnPurchase;
        }
    }
}
