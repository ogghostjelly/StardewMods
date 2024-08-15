using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Utils;
using System;

namespace OGJTransactions.Framework.Trackers
{
    public class DaysUntilHouseUpgradeChangedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly int OldValue;
        public readonly int NewValue;

        public DaysUntilHouseUpgradeChangedEventArgs(Farmer player, int oldValue, int newValue)
        {
            this.Player = player;
            this.OldValue = oldValue;
            this.NewValue = newValue;
        }

        public override string ToDebugString() => $"Days until house upgraded changed from `{this.OldValue}` to `{this.NewValue}`";
    }

    public class DaysUntilHouseUpgradeChangedTracker : Tracker<DaysUntilHouseUpgradeChangedEventArgs>
    {
        public DaysUntilHouseUpgradeChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            FarmerInitializer.Connect(InitializeFarmer);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.daysUntilHouseUpgrade.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFired(new DaysUntilHouseUpgradeChangedEventArgs(
                    player: farmer,
                    oldValue: oldValue,
                    newValue: newValue));
            };
        }
    }
}
