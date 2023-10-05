using StardewValley;
using System;
using System.Collections.Generic;


namespace OGJTransactions.Framework.Models
{
    /// <summary>
    /// Represents a single exchange of currency.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// The money the player had before the transaction.
        /// </summary>
        public int BeforeMoney;
        /// <summary>
        /// The money the player had after the transaction.
        /// </summary>
        public int AfterMoney;
        /// <summary>
        /// The time the transaction was made.
        /// </summary>
        public SDateTime dateTime;
        /// <summary>
        /// Info about the transaction.
        /// </summary>
        public List<string> notes = new List<string>();

        
        public Transaction()
        {
            dateTime = SDateTime.From(Game1.Date, Game1.timeOfDay);
        }

        public string GetId()
        {
            return $"{dateTime.DaysSinceStart}:{dateTime.timeOfDay}:{dateTime.gameTimeInterval}:{BeforeMoney}:{AfterMoney}";
        }
    }
}