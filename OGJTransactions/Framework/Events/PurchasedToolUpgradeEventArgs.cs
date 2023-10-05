using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased tool upgrade event arguments.
    /// </summary>
    public class PurchasedToolUpgradeEventArgs : InventoryExchangedEventArgs
    {
        public PurchasedToolUpgradeEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<(Item Item, int Amount)> ItemChange)
            : base(Player, AfterMoney, BeforeMoney, ItemChange)
        {
        }
    }
}
