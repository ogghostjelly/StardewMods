using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Inventory exchanged event arguments.
    /// </summary>
    public class InventoryExchangedEventArgs : MoneyChangedEventArgs
    {
        /// <summary>
        /// The items that changed in the inventory when the event fired.
        /// </summary>
        public readonly IEnumerable<(Item Item, int Amount)> ItemChange;

        public InventoryExchangedEventArgs(
            Farmer Player,
            int AfterMoney,
            int BeforeMoney,
            IEnumerable<(Item Item, int Amount)> ItemChange
            ) : base(Player, AfterMoney, BeforeMoney)
        {
            this.ItemChange = ItemChange;
        }
    }
}
