using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c> purchased a house upgrade from Robin.
    /// </summary>
    public class PurchasedHouseUpgradeTracker : Tracker<PurchasedHouseUpgradeEventArgs>
    {
        private bool hasFired = true;
        private (int Ticks, MoneyChangedEventArgs Data) lastMoney;
        private (int Ticks, InventoryChangedEventArgs Data) lastInventory;
        private int lastDayTicks;
        private readonly HashSet<Farmer> hasSubscribed = new HashSet<Farmer>();

        public PurchasedHouseUpgradeTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker)
            : base(Helper, Monitor)
        {
            moneyChangedTracker.Fired += OnMoneyChanged;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
            Helper.Events.Player.InventoryChanged += OnInventoryChanged;
        }

        private void OnFarmer_daysUntilHouseUpgradeChanged(Farmer farmer)
        {
            hasFired = false;
            lastDayTicks = Game1.ticks;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney = (Game1.ticks, args);
        }

        private void OnInventoryChanged(object sender, InventoryChangedEventArgs args)
        {
            lastInventory = (Game1.ticks, args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            // Connect farmers
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (hasSubscribed.Contains(farmer))
                    continue;

                farmer.daysUntilHouseUpgrade.fieldChangeEvent += (field, oldValue, newValue) =>
                {
                    OnFarmer_daysUntilHouseUpgradeChanged(farmer);
                };

                hasSubscribed.Add(farmer);
            }

            // Return if building made is in the same tick
            if (lastMoney.Ticks >= Game1.ticks)
                return;
            // Return if already fired
            if (hasFired)
                return;
            // Return if mismatched ticks
            if (lastMoney.Ticks != lastDayTicks)
                return;

            List<(Item Item, int Amount)> itemChange = new List<(Item Item, int Amount)>();

            if (lastMoney.Ticks == lastInventory.Ticks)
            {
                foreach (var item in lastInventory.Data.Added)
                    itemChange.Add((item, item.Stack));
                foreach (var item in lastInventory.Data.Removed)
                    itemChange.Add((item, -item.Stack));
                foreach (var value in lastInventory.Data.QuantityChanged)
                    itemChange.Add((value.Item, value.NewSize - value.OldSize));
            }

            OnFired(new PurchasedHouseUpgradeEventArgs(
                Player: lastMoney.Data.Player,
                AfterMoney: lastMoney.Data.AfterMoney,
                BeforeMoney: lastMoney.Data.BeforeMoney,
                ItemChange: itemChange));

            hasFired = true;
        }
    }
}
