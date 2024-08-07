using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Utils;

namespace OGJTransactions.Framework.Trackers
{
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
