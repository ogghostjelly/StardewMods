using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Events
{
    public class InventoryExchangedEventArgs : MoneyChangedEventArgs
    {
        public readonly IEnumerable<(Item Item, int Amount)> ItemChange;

        public InventoryExchangedEventArgs(
            Farmer Player,
            int AfterMoney,
            int BeforeMoney,
            IEnumerable<(Item Item, int Amount)> ItemChange
            ) : base(Player, AfterMoney, BeforeMoney)
        {
            this.ItemChange = ItemChange;
        }
    }
}
