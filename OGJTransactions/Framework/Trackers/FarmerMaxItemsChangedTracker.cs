using System;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class FarmerMaxItemsChangedEventArgs
    {
        public readonly Farmer Player;
        public readonly int OldMaxItems;
        public readonly int NewMaxItems;

        public FarmerMaxItemsChangedEventArgs(Farmer farmer, int oldValue, int newValue)
        {
            this.Player = farmer;
            this.OldMaxItems = oldValue;
            this.NewMaxItems = newValue;
        }
    }

    public class FarmerMaxItemsChangedTracker : Tracker<FarmerMaxItemsChangedEventArgs>
    {
        public FarmerMaxItemsChangedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                farmer.maxItems.fieldChangeEvent += (field, oldValue, newValue) =>
                {
                    OnFired(new FarmerMaxItemsChangedEventArgs(
                        farmer: farmer,
                        oldValue: oldValue,
                        newValue: newValue
                    ));
                };
            });
        }
    }
}
