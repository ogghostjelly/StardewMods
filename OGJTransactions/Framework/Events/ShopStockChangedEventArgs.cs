using System;
using System.Collections.Generic;
using System.Linq;
using StardewValley;
/*
using static OGJTransactions.Framework.ShopUtils;

namespace OGJTransactions.Framework.Events
{
    public class ShopStockChangedEventArgs : EventArgs
    {
        public readonly Shop Shop;
        public readonly GameLocation Location;
        public readonly Farmer Player;
        public readonly Dictionary<ISalable, int[]> OldStock;
        public readonly Dictionary<ISalable, int[]> NewStock;

        public ShopStockChangedEventArgs(
            Shop shop,
            GameLocation location,
            Farmer player,
            Dictionary<ISalable, int[]> oldStock,
            Dictionary<ISalable, int[]> newStock)
        {
            this.Shop = shop;
            this.Location = location;
            this.Player = player;
            this.OldStock = oldStock;
            this.NewStock = newStock;
        }

        public class Difference
        {
            public List<(ISalable key, int[] value)> Added = new List<(ISalable key, int[] value)>();
            public List<(ISalable key, int[] value)> Removed = new List<(ISalable key, int[] value)>();
            public List<(ISalable key, int[] oldValue, int[] newValue)> Changed = new List<(ISalable, int[], int[])>();

            internal Difference()
            {
            }
        }

        public Difference GetDifference()
        {
            bool CompareValues(int[] a, int[] b)
            {
                if (a.Length != b.Length)
                {
                    return false;
                }

                for (var i = 0; i < a.Length; i++)
                {
                    if (a[i] != b[i])
                    {
                        return false;
                    }
                }

                return true;
            }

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
                } else if (!CompareValues(this.OldStock[oldStockNames[key.Name]], this.NewStock[key]))
                {
                    difference.Changed.Add((key, this.OldStock[oldStockNames[key.Name]], this.NewStock[key]));
                }
            }

            return difference;
        }

        public string ToDebugString() => $"{this.Shop.Name} Stock Changed";
    }
}
*/