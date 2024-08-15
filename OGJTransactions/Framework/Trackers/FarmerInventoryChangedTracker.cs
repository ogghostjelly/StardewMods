using System;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class FarmerInventoryChangedEventArgs : InventoryChangedEventArgs
    {
        public readonly Farmer Player;

        public FarmerInventoryChangedEventArgs(Farmer farmer, int index, Item oldItem, Item newItem, int oldStack, int newStack, bool quantityChanged) : base(index, oldItem, newItem, oldStack, newStack, quantityChanged)
        {
            this.Player = farmer;
        }

        public override string ToDebugString()
        {
            var str = base.ToDebugString();
            str = Char.ToLowerInvariant(str[0]) + str.Substring(1);
            return $"Farmer '{this.Player?.displayName}' " + str;
        }
    }

    public class FarmerInventoryChangedTracker : Tracker<FarmerInventoryChangedEventArgs>
    {
        public FarmerInventoryChangedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                 var inventoryChangedTracker = new InventoryChangedTracker(Helper, Monitor, farmer.Items);

                inventoryChangedTracker.Fired += (sender, e) =>
                {
                    OnFired(new FarmerInventoryChangedEventArgs(
                        farmer: farmer,
                        index: e.Index,
                        oldItem: e.OldItem,
                        newItem: e.NewItem,
                        oldStack: e.OldStack,
                        newStack: e.NewStack,
                        quantityChanged: e.QuantityChanged
                    ));
                };
            });
        }
    }
}
