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
    /// Adds transactions to players depending on things happening in-game.
    /// </summary>
    public class TransactionTracker
    {
        protected IModHelper Helper;
        protected IMonitor Monitor;
        internal ModEntry ModInstance;

        private readonly Dictionary<Farmer, (int Ticks, Transaction Transaction)> queuedData
            = new Dictionary<Farmer, (int Ticks, Transaction Transaction)>();

        internal TransactionTracker(ModEntry mod)
        {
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

        // Tick //

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            bool hasModifiedTransactions = false;

            foreach (var (farmer, data) in queuedData)
            {
                if (data.Transaction is null)
                    continue;

                if (!Helper.ShouldTrack(farmer))
                    continue;

                if (Game1.ticks < data.Ticks + 1)
                    continue;

                farmer.AddTransaction(data.Transaction);
                queuedData[farmer] = (0, null);
                hasModifiedTransactions = true;
            }

            if (!hasModifiedTransactions)
                return;

            Dictionary<string, Transaction> transactionIds = new Dictionary<string, Transaction>();
            Dictionary<Farmer, List<Transaction>> transactions = new Dictionary<Farmer, List<Transaction>>();
            Dictionary<Farmer, List<Transaction>> removeQueue = new Dictionary<Farmer, List<Transaction>>();

            // Find duplicates
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                transactions.Add(farmer, farmer.GetTransactions());
                removeQueue.Add(farmer, new List<Transaction>());

                foreach (Transaction transaction in transactions[farmer])
                {
                    string id = transaction.GetId();

                    if (!transactionIds.ContainsKey(id))
                    {
                        transactionIds.Add(id, transaction);
                    }
                    else if (transaction.notes.Count > transactionIds[id].notes.Count)
                    {
                        removeQueue[farmer].Add(transactionIds[id]);
                    }
                    else
                    {
                        removeQueue[farmer].Add(transaction);
                    }
                }
            }

            // Remove Duplicates
            foreach (var (farmer, value) in removeQueue)
            {
                foreach (Transaction transaction in value)
                {
                    transactions[farmer].Remove(transaction);
                }
            }

            // Write
            foreach (var (farmer, value) in transactions)
            {
                if (Helper.ShouldTrack(farmer))
                {
                    farmer.SetTransactions(value);
                }
            }
        }

        // Event Utils //

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            DefaultIfNull(args.Player);
            SetTransactionFromArgs(args);
        }

        private void HandleMoneyChangedEvent(object sender, MoneyChangedEventArgs args)
        {
            DefaultIfNull(args.Player);

            if (args is SoldShippingBinItemsEventArgs)
            {
                SoldShippingBinItemsEventArgs e = (SoldShippingBinItemsEventArgs)args;
                foreach (var item in e.ShippedItems)
                {
                    // e.g Shipped 'Stone' 4
                    AddNote(args.Player, $"Shipped '{item.DisplayName}' {item.Stack}");
                }
            }

            if (args is PurchasedFarmAnimalEventArgs)
            {
                PurchasedFarmAnimalEventArgs e = (PurchasedFarmAnimalEventArgs)args;
                // e.g Purchased 'Brown Chicken'
                AddNote(args.Player, $"Purchased '{e.PurchasedAnimal.displayType}'");
            }

            if (args is InventoryExchangedEventArgs)
            {
                InventoryExchangedEventArgs e = (InventoryExchangedEventArgs)args;
                foreach ((Item Item, int Amount) value in e.ItemChange)
                {
                    // e.g 'Wood' +125
                    AddNote(args.Player, $"'{value.Item.DisplayName}' {value.Amount.ToString("+#,#;-#,#")}");
                }
            }

            if (args is PurchasedBuildingEventArgs)
            {
                PurchasedBuildingEventArgs e = (PurchasedBuildingEventArgs)args;
                foreach (var building in e.BuildingsPurchased)
                {
                    // e.g Purchased 'Small Coop'
                    AddNote(args.Player, $"Purchased '{building.buildingType}'");
                }
            }

            if (args is PurchasedHouseUpgradeEventArgs)
            {
                // e.g Purchased 'House Upgrade 0'
                AddNote(args.Player, $"Purchased 'House Upgrade {args.Player.HouseUpgradeLevel}'");
            }

            if (args is PurchasedToolUpgradeEventArgs)
            {
                // e.g Purchased 'Copper Axe Upgrade'
                AddNote(args.Player, $"Purchased '{args.Player.toolBeingUpgraded.Value.DisplayName} Upgrade'");
            }
        }

        // Utils //

        public void SetTransactionFromArgs(MoneyChangedEventArgs args)
        {
            queuedData[args.Player].Transaction.BeforeMoney = args.BeforeMoney;
            queuedData[args.Player].Transaction.AfterMoney = args.AfterMoney;

            Monitor.Log($"| {args.Player.displayName, -16} |", LogLevel.Info);
            Monitor.Log($"{queuedData[args.Player].Transaction.dateTime.ToLocaleString()} {queuedData[args.Player].Transaction.dateTime.ToTimeString()}", LogLevel.Info);
            Monitor.Log($"Before: {queuedData[args.Player].Transaction.BeforeMoney} After: {queuedData[args.Player].Transaction.AfterMoney} Difference: {queuedData[args.Player].Transaction.AfterMoney - queuedData[args.Player].Transaction.BeforeMoney}", LogLevel.Info);
        }

        public void DefaultIfNull(Farmer key)
        {
            if (!queuedData.ContainsKey(key))
                queuedData.Add(key, (Game1.ticks, new Transaction()));

            if (queuedData[key].Transaction is null)
                queuedData[key] = (Game1.ticks, new Transaction());
        }

        public void AddNote(Farmer key, string note)
        {
            Monitor.Log($"{key.displayName} {note}", LogLevel.Info);
            queuedData[key].Transaction.notes.Add(note);
        }
    }
}
