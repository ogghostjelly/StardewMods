using System;
using StardewValley;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Money changed event arguments.
    /// </summary>
    public class MoneyChangedEventArgs : EventArgs
    {
        /// <summary>
        /// The player who's money changed.
        /// Is null when using shared money.
        /// </summary>
        public readonly Farmer Player;
        /// <summary>
        /// How much money the player had after it changed.
        /// </summary>
        public readonly int AfterMoney;
        /// <summary>
        /// How much money the player had before it changed.
        /// </summary>
        public readonly int BeforeMoney;


        public MoneyChangedEventArgs(Farmer Player, int AfterMoney, int BeforeMoney)
        {
            this.Player = Player;
            this.AfterMoney = AfterMoney;
            this.BeforeMoney = BeforeMoney;
        }
    }
}
