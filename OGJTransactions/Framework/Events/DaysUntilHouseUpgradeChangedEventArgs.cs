using System;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    public class DaysUntilHouseUpgradeChangedEventArgs : EventArgs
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

        public string ToDebugString() => $"Days Until House Upgraded Changed | {this.OldValue} -> {this.NewValue}";
    }
}
