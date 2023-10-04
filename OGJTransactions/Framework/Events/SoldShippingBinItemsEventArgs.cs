using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Events
{
    public class SoldShippingBinItemsEventArgs : MoneyChangedEventArgs
    {
        public readonly IEnumerable<Item> ShippedItems;

        public SoldShippingBinItemsEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, IEnumerable<Item> ShippedItems)
            : base(Player, AfterMoney, BeforeMoney)
        {
            this.ShippedItems = ShippedItems;
        }
    }
}
