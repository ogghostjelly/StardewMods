using System.Collections.Generic;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased farm animal event arguments.
    /// </summary>
    public class FarmAnimalPurchasedEventArgs : InventoryExchangeEventArgs
    {
        /// <summary>
        /// The purchased animal.
        /// </summary>
        public readonly FarmAnimal PurchasedAnimal;

        public FarmAnimalPurchasedEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<InventoryModifiedEventArgs> InventoryModifications, FarmAnimal PurchasedAnimal)
            : base(Player, AfterMoney, BeforeMoney, InventoryModifications)
        {
            this.PurchasedAnimal = PurchasedAnimal;
        }
    }
}
