using System.Collections.Generic;
using System.Linq;
using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    /*public class ShopStockChangedTracker : Tracker<ShopStockChangedEventArgs>
    {
        private Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, int[]>>> cachedStocks
            = new Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, int[]>>>();

        public ShopStockChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
            Helper.Events.GameLoop.ReturnedToTitle += GameLoop_ReturnedToTitle;
        }

        private void GameLoop_ReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
        {
            cachedStocks.Clear();
        }

        private static bool CompareStocks(Dictionary<ISalable, int[]> a, Dictionary<ISalable, int[]> b)
        {
            if (a == null) return b == null;
            if (b == null) return a == null;

            return a.Count == b.Count && a.Keys.All((k) =>
            {
                return b.Keys.Any((l) =>
                {
                    return l.Name == k.Name && (
                        a[k][0] == b[l][0] &&
                        a[k][1] == b[l][1]
                    );
                });
            });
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
                    cachedStocks.Add(key, new Dictionary<string, Dictionary<ISalable, int[]>>());
                }

                foreach (var shop in ShopUtils.GetShopsInLocation(location.Name))
                {
                    if (!cachedStocks[key].ContainsKey(shop.Name))
                    {
                        cachedStocks[key].Add(shop.Name, null);
                    }

                    var currentStock = shop.GetStock(location.Name, player);
                    var previousStock = cachedStocks[key][shop.Name];

                    if (!CompareStocks(currentStock, previousStock))
                    {
                        cachedStocks[key][shop.Name] = currentStock;

                        if (previousStock != null)
                        {
                            OnFired(new ShopStockChangedEventArgs(
                                shop: shop,
                                location: location,
                                player: player,
                                oldStock: previousStock,
                                newStock: currentStock));
                        }
                    }
                }
            }
        }
    }*/
}
