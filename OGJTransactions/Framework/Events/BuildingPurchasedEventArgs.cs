using System.Collections.Generic;
using StardewValley;
using StardewValley.Buildings;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased building event arguments.
    /// </summary>
    public class BuildingPurchasedEventArgs : InventoryExchangeEventArgs 
    {
        /// <summary>
        /// The purchased buildings.
        /// </summary>
        public readonly IEnumerable<Building> BuildingsPurchased;

        public BuildingPurchasedEventArgs(
            Farmer Player,
            int AfterMoney,
            int BeforeMoney,
            IEnumerable<InventoryModifiedEventArgs> InventoryModifications,
            IEnumerable<Building> BuildingsPurchased
            ) : base(Player, AfterMoney, BeforeMoney, InventoryModifications)
        {
            this.BuildingsPurchased = BuildingsPurchased;
        }
    }
}
