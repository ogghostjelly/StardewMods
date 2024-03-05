using System;
using StardewValley;

namespace OGJTransactions.Framework.Events
{
    public class ToolBeingUpgradedChangedEventArgs : EventArgs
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

        public string ToDebugString() => $"Tool Being Upgraded Changed | {this.OldTool} -> {this.NewTool}";
    }
}
