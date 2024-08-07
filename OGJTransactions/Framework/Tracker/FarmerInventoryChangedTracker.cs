using System;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Tracker
{
    public class FarmerInventoryChangedEventArgs : InventoryChangedEventArgs
    {
        public readonly Farmer Farmer;

        public FarmerInventoryChangedEventArgs(Farmer farmer, int index, Item oldItem, Item newItem, int oldStack, int newStack, bool quantityChanged) : base(index, oldItem, newItem, oldStack, newStack, quantityChanged)
        {
            this.Farmer = farmer;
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
                        oldStack: e.OldItem?.Stack ?? 0,
                        newStack: e.NewItem?.Stack ?? 0,
                        quantityChanged: e.QuantityChanged
                    ));
                };
            });
        }
    }
}
