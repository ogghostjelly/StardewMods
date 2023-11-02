using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Sold shipping bin items event arguments.
    /// </summary>
    public class ShippingBinItemsSoldEventArgs : MoneyChangedEventArgs
    {
        /// <summary>
        /// The shipped items.
        /// </summary>
        public readonly IEnumerable<Item> ShippedItems;

        public ShippingBinItemsSoldEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<Item> ShippedItems)
            : base(Player, AfterMoney, BeforeMoney)
        {
            this.ShippedItems = ShippedItems;
        }
    }
}
