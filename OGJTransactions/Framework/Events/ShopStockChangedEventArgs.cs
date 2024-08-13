using System;
using System.Collections.Generic;
using System.Linq;
using StardewValley;
using OGJTransactions.Framework.Trackers;

namespace OGJTransactions.Framework.Events
{
    public class ShopStockChangedEventArgs : EventArgs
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

        public string ToDebugString() => $"{this.ShopId} Stock Changed";
    }
}