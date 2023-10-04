using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when an <c>Item</c> is removed from a <c>Farmer</c>'s inventory and their money increases (Sold) or
    ///        when an <c>Item</c> is added   to   a <c>Farmer</c>'s inventory and their money decreases (Bought).
    /// </summary>
    public class InventoryExchangedTracker : Tracker<InventoryExchangedEventArgs>
    {
        private (int Ticks, MoneyChangedEventArgs Data) lastMoney;
        private (int Ticks, InventoryChangedEventArgs Data) lastInventory;

        public InventoryExchangedTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker) : base(Helper, Monitor)
        {
            moneyChangedTracker.Fired += OnMoneyChanged;
            Helper.Events.Player.InventoryChanged += OnInventoryChanged;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney = (Game1.ticks, args);
            Check();
        }

        private void OnInventoryChanged(object sender, InventoryChangedEventArgs args)
        {
            lastInventory = (Game1.ticks, args);
            Check();
        }

        private void Check()
        {
            if (lastMoney.Ticks != lastInventory.Ticks)
                return;

            List<(Item Item, int Amount)> itemChange = new List<(Item Item, int Amount)>();
            int purchasedCount = 0;
            int soldCount = 0;
            int income = lastMoney.Data.AfterMoney - lastMoney.Data.BeforeMoney;

            foreach (var item in lastInventory.Data.Added)
            {
                itemChange.Add((item, item.Stack));
                purchasedCount++;
            }
            foreach (var item in lastInventory.Data.Removed)
            {
                itemChange.Add((item, -item.Stack));
                soldCount++;
            }
            foreach (var value in lastInventory.Data.QuantityChanged)
            {
                int stackDifference = value.NewSize - value.OldSize;
                itemChange.Add((value.Item, stackDifference));
                if (stackDifference > 0)
                    purchasedCount++;
                else if (stackDifference < 0)
                    soldCount++;
            }

            // If sold but money decreased, then return.
            if (purchasedCount == 0 && soldCount != 0 && income < 0)
                return;
            // If purchased but money increased, then return.
            if (soldCount == 0 && purchasedCount != 0 && income > 0)
                return;

            OnFired(new InventoryExchangedEventArgs(
                Player: lastMoney.Data.Player,
                AfterMoney: lastMoney.Data.AfterMoney,
                BeforeMoney: lastMoney.Data.BeforeMoney,
                ItemChange: itemChange));
        }
    }
}
