using Netcode;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using OGJTransactions.Framework.Utils;
using StardewValley.Inventories;
using System;

namespace OGJTransactions.Framework.Trackers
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

    public class ShippingBinItemChangedTracker : Tracker<ShippingBinItemChangedEventArgs>
    {
        public ShippingBinItemChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;

            FarmerInitializer.Connect(InitializeFarmer);
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            var sharedShippingBin = Helper.Reflection.GetField<NetRef<Inventory>>(Game1.getFarm(), "sharedShippingBin").GetValue();

            new InventoryChangedTracker(Helper, Monitor, sharedShippingBin.Value).Fired += (_, e) =>
            {
                if (e.QuantityChanged)
                {
                    return;
                }

                if (e.OldItem == null && e.NewItem != null)
                {
                    OnFired(null, e.NewItem, true);
                }

                if (e.OldItem != null && e.NewItem == null)
                {
                    OnFired(null, e.OldItem, false);
                }
            };
        }

        private void InitializeFarmer(Farmer farmer)
        {
            new InventoryChangedTracker(Helper, Monitor, farmer.personalShippingBin.Value).Fired += (sender, e) =>
            {
                if (e.QuantityChanged)
                {
                    return;
                }

                if (e.OldItem == null && e.NewItem != null)
                {
                    OnFired(farmer, e.NewItem, true);
                }

                if (e.OldItem != null && e.NewItem == null)
                {
                    OnFired(farmer, e.OldItem, false);
                }
            };
        }

        private void OnFired(Farmer player, Item item, bool added)
        {
            OnFired(new ShippingBinItemChangedEventArgs(
                player: player,
                item: item,
                added: added));
        }
    }
}
