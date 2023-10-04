using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c> purchased a <c>Building</c>.
    /// </summary>
    public class PurchasedBuildingTracker : Tracker<PurchasedBuildingEventArgs>
    {
        private bool hasFired = true;
        private (int Ticks, MoneyChangedEventArgs Data) lastMoney;
        private (int Ticks, InventoryChangedEventArgs Data) lastInventory;
        private (int Ticks, BuildingListChangedEventArgs Data) lastBuilding;


        public PurchasedBuildingTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker) : base(Helper, Monitor)
        {
            moneyChangedTracker.Fired += OnMoneyChanged;
            Helper.Events.World.BuildingListChanged += OnBuildingListChanged;
            Helper.Events.Player.InventoryChanged += OnInventoryChanged;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney = (Game1.ticks, args);
            hasFired = false;
        }

        private void OnBuildingListChanged(object sender, BuildingListChangedEventArgs args)
        {
            lastBuilding = (Game1.ticks, args);
        }

        private void OnInventoryChanged(object sender, InventoryChangedEventArgs args)
        {
            lastInventory = (Game1.ticks, args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            // Return if world not ready
            if (!Context.IsWorldReady)
                return;
            // Return if building made is in the same tick
            if (lastMoney.Ticks >= Game1.ticks)
                return;
            // Return if already fired
            if (hasFired)
                return;
            // Return if mismatched ticks
            if (lastMoney.Ticks != lastBuilding.Ticks)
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

            OnFired(new PurchasedBuildingEventArgs(
                Player: lastMoney.Data.Player,
                AfterMoney: lastMoney.Data.AfterMoney,
                BeforeMoney: lastMoney.Data.BeforeMoney,
                ItemChange: itemChange,
                BuildingsPurchased: lastBuilding.Data.Added));

            hasFired = true;
        }
    }
}
