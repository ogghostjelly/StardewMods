using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased house upgrade event arguments.
    /// </summary>
    public class PurchasedHouseUpgradeEventArgs : InventoryExchangedEventArgs
    {
        public PurchasedHouseUpgradeEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<(Item Item, int Amount)> ItemChange)
            : base(Player, AfterMoney, BeforeMoney, ItemChange)
        {
        }
    }
}
