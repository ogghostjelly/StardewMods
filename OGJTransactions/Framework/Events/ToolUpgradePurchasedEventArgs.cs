using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased tool upgrade event arguments.
    /// </summary>
    public class ToolUpgradePurchasedEventArgs : InventoryExchangeEventArgs
    {
        public ToolUpgradePurchasedEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<InventoryModifiedEventArgs> InventoryModifications)
            : base(Player, AfterMoney, BeforeMoney, InventoryModifications)
        {
        }
    }
}
