using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased house upgrade event arguments.
    /// </summary>
    public class HouseUpgradePurchasedEventArgs : InventoryExchangeEventArgs
    {
        public HouseUpgradePurchasedEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<InventoryModifiedEventArgs> InventoryModifications)
            : base(Player, AfterMoney, BeforeMoney, InventoryModifications)
        {
        }
    }
}