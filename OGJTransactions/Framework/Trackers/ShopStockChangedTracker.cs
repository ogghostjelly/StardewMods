using System.Collections.Generic;
using System.Linq;
using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class ShopStockChangedTracker : Tracker<ShopStockChangedEventArgs>
    {
        public static bool CompareValues(ItemStockInformation a, ItemStockInformation b)
        {

            if (a.Price != b.Price)
            {
                return false;
            }
            if (a.Stock != b.Stock)
            {
                return false;
            }
            if (a.TradeItem != b.TradeItem)
            {
                return false;
            }
            if (a.TradeItemCount != b.TradeItemCount)
            {
                return false;
            }
            if (a.LimitedStockMode != b.LimitedStockMode)
            {
                return false;
            }
            if (a.SyncedKey != b.SyncedKey)
            {
                return false;
            }
            if (a.ItemToSyncStack != b.ItemToSyncStack)
            {
                return false;
            }
            if (a.StackDrawType != b.StackDrawType)
            {
                return false;
            }
            /*if (a.ActionsOnPurchase != b.ActionsOnPurchase)
            {
                return false;
            }*/

            return true;
        }

        public static bool CompareStocks(Dictionary<ISalable, ItemStockInformation> a, Dictionary<ISalable, ItemStockInformation> b)
        {
            if (a == null) return b == null;
            if (b == null) return a == null;

            return a.Count == b.Count && a.Keys.All((k) =>
            {
                return b.Keys.Any((l) =>
                {
                    return l.Name == k.Name && CompareValues(a[k], b[l]);
                });
            });
        }

        private Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, ItemStockInformation>>> cachedStocks
            = new Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, ItemStockInformation>>>();

        public ShopStockChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
            Helper.Events.GameLoop.ReturnedToTitle += GameLoop_ReturnedToTitle;
        }

        private void GameLoop_ReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
        {
            cachedStocks.Clear();
        }

        private void GameLoop_UpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
            {
                return;
            }

            foreach (var player in Game1.getOnlineFarmers())
            {
                var location = player.currentLocation;
                var key = (location.Name, player);

                if (!cachedStocks.ContainsKey(key))
                {
                    cachedStocks.Add(key, new Dictionary<string, Dictionary<ISalable, ItemStockInformation>>());
                }

                foreach (var shopId in ShopUtils.GetShopsInLocation(location.Name))
                {
                    if (!cachedStocks[key].ContainsKey(shopId))
                    {
                        cachedStocks[key].Add(shopId, null);
                    }

                    var currentStock = ShopUtils.GetShopStock(shopId, location, player);
                    var previousStock = cachedStocks[key][shopId];

                    if (!CompareStocks(currentStock, previousStock))
                    {
                        cachedStocks[key][shopId] = currentStock;

                        if (previousStock != null)
                        {
                            OnFired(new ShopStockChangedEventArgs(
                                shopId: shopId,
                                location: location,
                                player: player,
                                oldStock: previousStock,
                                newStock: currentStock));
                        }
                    }
                }
            }
        }
    }
}
