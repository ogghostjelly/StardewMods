using System;
using StardewValley;

namespace OGJTransactions.Framework.Events
{
    public class MoneyChangedEventArgs : EventArgs
    {
        /// <summary>The player who's money changed. Is null when using shared money.</summary>
        public readonly Farmer Player;
        /// <summary>How much money the player had after it changed.</summary>
        public readonly int NewMoney;
        /// <summary>How much money the player had before it changed.</summary>
        public readonly int OldMoney;


        public MoneyChangedEventArgs(Farmer player, int oldMoney, int newMoney)
        {
            this.Player = player;
            this.OldMoney = oldMoney;
            this.NewMoney = newMoney;
        }

        public string ToDebugString() => $"Money Changed | {this.Player.Name} | {this.OldMoney} -> {this.NewMoney}";
    }
}
