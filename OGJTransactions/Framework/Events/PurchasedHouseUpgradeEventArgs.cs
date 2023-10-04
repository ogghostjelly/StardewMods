using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Trackers;


namespace OGJTransactions.Framework.Events
{
    public class PurchasedHouseUpgradeEventArgs : InventoryExchangedEventArgs
    {
        public PurchasedHouseUpgradeEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<(Item Item, int Amount)> ItemChange)
            : base(Player, AfterMoney, BeforeMoney, ItemChange)
        {
        }
    }
}
