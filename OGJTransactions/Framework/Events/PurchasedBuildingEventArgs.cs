using System;
using System.Collections.Generic;
using StardewValley;
using StardewValley.Buildings;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Events
{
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
