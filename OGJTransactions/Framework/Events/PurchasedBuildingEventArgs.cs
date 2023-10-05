using System.Collections.Generic;
using StardewValley;
using StardewValley.Buildings;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased building event arguments.
    /// </summary>
    public class PurchasedBuildingEventArgs : InventoryExchangedEventArgs
    {
        /// <summary>
        /// The purchased building.
        /// </summary>
        public readonly IEnumerable<Building> BuildingsPurchased;


        public PurchasedBuildingEventArgs(
            Farmer Player,
            int AfterMoney,
            int BeforeMoney,
            IEnumerable<(Item Item, int Amount)> ItemChange,
            IEnumerable<Building> BuildingsPurchased
            ) : base(Player, AfterMoney, BeforeMoney, ItemChange)
        {
            this.BuildingsPurchased = BuildingsPurchased;
        }
    }
}
