using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Utils;
using System;

namespace OGJTransactions.Framework.Trackers
{
    public class ToolBeingUpgradedChangedEventArgs : TrackerEventArgs
    {
        /// <summary>The player whose tool upgrade changed.</summary>
        public readonly Farmer Player;
       
        /// <summary>The previous tool being upgraded.</summary>
        public readonly Tool OldTool;

        /// <summary>The new tool being upgraded</summary>
        public readonly Tool NewTool;

        public ToolBeingUpgradedChangedEventArgs(Farmer player, Tool oldTool, Tool newTool)
        {
            this.Player = player;
            this.OldTool = oldTool;
            this.NewTool = newTool;
        }

        public override string ToDebugString() => $"Tool being upgraded changed for '{this.Player?.displayName}' from '{this.OldTool?.DisplayName}' to '{this.NewTool?.DisplayName}'";
    }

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
