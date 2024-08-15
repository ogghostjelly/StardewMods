using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class ShopStockChangedEventArgs : TrackerEventArgs
    {
        public readonly string ShopId;
        public readonly GameLocation Location;
        public readonly Farmer Player;
        public readonly Dictionary<ISalable, ItemStockInformation> OldStock;
        public readonly Dictionary<ISalable, ItemStockInformation> NewStock;

        public ShopStockChangedEventArgs(
            string shopId,
            GameLocation location,
            Farmer player,
            Dictionary<ISalable, ItemStockInformation> oldStock,
            Dictionary<ISalable, ItemStockInformation> newStock)
        {
            this.ShopId = shopId;
            this.Location = location;
            this.Player = player;
            this.OldStock = oldStock;
            this.NewStock = newStock;
        }

        public class Difference
        {
            public List<(ISalable key, ItemStockInformation value)> Added = new List<(ISalable key, ItemStockInformation value)>();
            public List<(ISalable key, ItemStockInformation value)> Removed = new List<(ISalable key, ItemStockInformation value)>();
            public List<(ISalable key, ItemStockInformation oldValue, ItemStockInformation newValue)> Changed = new List<(ISalable, ItemStockInformation, ItemStockInformation)>();

            internal Difference()
            {
            }
        }

        public Difference GetDifference()
        {
            var difference = new Difference();
            var oldStockNames = new Dictionary<string, ISalable>();
            var newStockNames = new Dictionary<string, ISalable>();

            foreach (var key in this.NewStock.Keys) newStockNames.Add(key.Name, key);
            foreach (var key in this.OldStock.Keys) oldStockNames.Add(key.Name, key);

            foreach (var key in this.OldStock.Keys)
            {
                if (!newStockNames.ContainsKey(key.Name))
                {
                    difference.Removed.Add((key, this.OldStock[key]));
                }
            }

            foreach (var key in this.NewStock.Keys)
            {
                if (!oldStockNames.ContainsKey(key.Name))
                {
                    difference.Added.Add((key, this.NewStock[key]));
                } else if (!ShopStockChangedTracker.CompareValues(this.OldStock[oldStockNames[key.Name]], this.NewStock[key]))
                {
                    difference.Changed.Add((key, this.OldStock[oldStockNames[key.Name]], this.NewStock[key]));
                }
            }
 
            return difference;
        }

        public override string ToDebugString() => $"'{this.ShopId}' stock changed for '{this.Player?.displayName}' in '{this.Location?.DisplayName}'";
    }

    /// <summary>
    /// Detects changes in a shops stock.
    /// Only detects changes in shops that are in the same location as the current online farmers.
    /// </summary>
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

                foreach (var shopId in ShopUtils.GetShopsInLocation(player, location.Name))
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
