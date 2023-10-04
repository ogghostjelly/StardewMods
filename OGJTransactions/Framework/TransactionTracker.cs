using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Models;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Adds transactions to a player depending on things happening in-game.
    /// </summary>
    public class TransactionTracker
    {
        public Farmer Player;
        public Func<bool> canTrack;
        protected IModHelper Helper;
        protected IMonitor Monitor;
        internal ModEntry ModInstance;

        private (int Ticks, Transaction Transaction) queuedData = (-1, null);

        internal TransactionTracker(Farmer player, ModEntry mod)
        {
            this.Player = player;
            this.Helper = mod.Helper;
            this.Monitor = mod.Monitor;
            this.ModInstance = mod;

            this.Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;

            OGJTracker.MoneyChanged += OnMoneyChanged;

            OGJTracker.PurchasedBuilding += HandleMoneyChangedEvent;
            OGJTracker.InventoryExchanged += HandleMoneyChangedEvent;
            OGJTracker.PurchasedHouseUpgrade += HandleMoneyChangedEvent;
            OGJTracker.PurchasedToolUpgrade += HandleMoneyChangedEvent;
            OGJTracker.PurchasedFarmAnimal += HandleMoneyChangedEvent;
            OGJTracker.SoldShippingBinItems += HandleMoneyChangedEvent;
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            if (queuedData.Transaction is null)
                return;

            if (!canTrack())
                return;

            if (Game1.ticks < queuedData.Ticks + 1)
                return;

            Player.AddTransaction(queuedData.Transaction);
            queuedData.Transaction = null;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            if (Game1.player.team.useSeparateWallets.Value && args.Player != Player)
                return;

            ValidateQueuedData();
            queuedData.Transaction.BeforeMoney = args.BeforeMoney;
            queuedData.Transaction.AfterMoney = args.AfterMoney;

            Monitor.Log($"{queuedData.Transaction.dateTime.ToLocaleString()} {queuedData.Transaction.dateTime.ToTimeString()}", LogLevel.Info);
            Monitor.Log($"Before: {queuedData.Transaction.BeforeMoney} After: {queuedData.Transaction.AfterMoney} Difference: {queuedData.Transaction.AfterMoney - queuedData.Transaction.BeforeMoney}", LogLevel.Info);
        }

        private void HandleMoneyChangedEvent(object sender, MoneyChangedEventArgs args)
        {
            if (args.Player != Player)
                return;

            ValidateQueuedData();
            if (args is SoldShippingBinItemsEventArgs)
            {
                SoldShippingBinItemsEventArgs e = (SoldShippingBinItemsEventArgs)args;
                foreach (var item in e.ShippedItems)
                {
                    // e.g Shipped 'Stone' 4
                    QueuedTransactionAddNote($"Shipped '{item.DisplayName}' {item.Stack}");
                }
            }

            if (args is PurchasedFarmAnimalEventArgs)
            {
                PurchasedFarmAnimalEventArgs e = (PurchasedFarmAnimalEventArgs)args;
                // e.g Purchased 'Brown Chicken'
                QueuedTransactionAddNote($"Purchased '{e.PurchasedAnimal.displayType}'");
            }

            if (args is InventoryExchangedEventArgs)
            {
                InventoryExchangedEventArgs e = (InventoryExchangedEventArgs)args;
                foreach ((Item Item, int Amount) value in e.ItemChange)
                {
                    // e.g 'Wood' +125
                    QueuedTransactionAddNote($"'{value.Item.DisplayName}' {value.Amount.ToString("+#,#;-#,#")}");
                }
            }

            if (args is PurchasedBuildingEventArgs)
            {
                PurchasedBuildingEventArgs e = (PurchasedBuildingEventArgs)args;
                foreach (var building in e.BuildingsPurchased)
                {
                    // e.g Purchased 'Small Coop'
                    QueuedTransactionAddNote($"Purchased '{building.buildingType}'");
                }
            }

            if (args is PurchasedHouseUpgradeEventArgs)
            {
                // e.g Purchased 'House Upgrade 0'
                QueuedTransactionAddNote($"Purchased 'House Upgrade {args.Player.HouseUpgradeLevel}'");
            }

            if (args is PurchasedToolUpgradeEventArgs)
            {
                // e.g Purchased 'Copper Axe Upgrade'
                QueuedTransactionAddNote($"Purchased '{args.Player.toolBeingUpgraded.Value.DisplayName} Upgrade'");
            }
        }

        private void ValidateQueuedData()
        {
            if (queuedData.Transaction is null)
                queuedData = (Game1.ticks, new Transaction());
        }

        private void QueuedTransactionAddNote(string note)
        {
            Monitor.Log($"{note}");
            queuedData.Transaction.notes.Add(note);
        }
    }
}
