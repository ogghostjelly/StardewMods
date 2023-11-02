using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    public class InventoryExchangeEventArgs : MoneyChangedEventArgs
    {
        /// <summary>
        /// Modifications made to the inventory at the time of the transaction.
        /// </summary>
        public readonly IEnumerable<InventoryModifiedEventArgs> InventoryModifications;

        public InventoryExchangeEventArgs(
            Farmer Player,
            int AfterMoney,
            int BeforeMoney,
            IEnumerable<InventoryModifiedEventArgs> InventoryModifications)
            : base(Player, AfterMoney, BeforeMoney)
        {
            this.InventoryModifications = InventoryModifications;
        }
    }
}
