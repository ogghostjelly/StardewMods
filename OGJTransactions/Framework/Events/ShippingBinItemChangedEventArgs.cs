using System;
using System.Collections;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    public class ShippingBinItemChangedEventArgs : EventArgs
    {
        public readonly Farmer Player;
        public readonly Item Item;
        public readonly bool Added;

        public ShippingBinItemChangedEventArgs(Farmer player, Item item, bool added)
        {
            this.Player = player;
            this.Item = item;
            this.Added = added;
        }

        public string ToDebugString() => $"Shipping Bin Item Changed | {this.Player.Name} | {(this.Added ? "Added" : "Removed")} {this.Item.Name} x{this.Item.Stack}";
    }
}
