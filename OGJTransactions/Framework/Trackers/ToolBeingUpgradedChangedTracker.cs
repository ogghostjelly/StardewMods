using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Utils;

namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Tool being upgraded changed tracker.
    /// Fires after to tool upgrade is bought.
    /// </summary>
    public class ToolBeingUpgradedChangedTracker : Tracker<ToolBeingUpgradedChangedEventArgs>
    {
        public ToolBeingUpgradedChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            FarmerInitializer.Connect(InitializeFarmer);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.toolBeingUpgraded.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFired(new ToolBeingUpgradedChangedEventArgs(
                    player: farmer,
                    oldTool: oldValue,
                    newTool: newValue));
            };
        }
    }
}
