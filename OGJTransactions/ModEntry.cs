using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework;
using OGJTransactions.Framework.Models;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework.Events;
using System.Linq;


// [<Singleplayer>] [<MultiplayerShared>] [<MutliplayerSplit>] <NameOfTracker>
// [*] [*] [*] MoneyChangedTracker
// [*] [*] [*] InventoryModifiedTracker
// [*] [*] [*] InventoryExchangeTracker
// [*] [*] [*] BuildingPurchasedTracker
// [*] [*] [*] HouseUpgradePurchasedTracker
// [*] [*] [*] ToolUpgradePurchasedTracker
// [*] [*] [*] ShippingBinItemsSoldTracker
// [*] [*] [*] FarmAnimalPurchasedTracker
// WOOHOOO!!!!!

// [<Supported>] <NameOfEventArgs>
// [*] MoneyChangedEventArgs
// [*] InventoryExchangeEventArgs
// [*] BuildingPurchasedEventArgs
// [*] HouseUpgradePurchasedEventArgs
// [*] ToolUpgradePurchasedEventArgs
// [*] ShippingBinItemsSoldEventArgs
// [*] FarmAnimalPurchasedEventArgs
// YEAHHHH!!!!


namespace OGJTransactions
{
    internal sealed class ModEntry : Mod
    {
        internal class Data<T>
        {
            public readonly int ticks;
            public readonly T data;

            public Data(int ticks, T data)
            {
                this.ticks = ticks;
                this.data = data;
            }
        }


        internal ConsoleCommands consoleCommands;
        internal DebugPrinter debugPrinter;

        internal MoneyChangedTracker moneyChangedTracker;
        internal BuildingPurchasedTracker buildingPurchasedTracker;
        internal HouseUpgradePurchasedTracker houseUpgradePurchasedTracker;
        internal ToolUpgradePurchasedTracker toolUpgradePurchasedTracker;
        internal FarmAnimalPurchasedTracker farmAnimalPurchasedTracker;
        internal ShippingBinItemsSoldTracker shippingBinItemsSoldTracker;
        internal InventoryModifiedTracker inventoryModifiedTracker;
        internal InventoryExchangeTracker inventoryExchangeTracker;

        private Data<InventoryExchangeEventArgs> lastExchange;
        private Data<MoneyChangedEventArgs> lastEvent;

        public override void Entry(IModHelper helper)
        {
            moneyChangedTracker = new MoneyChangedTracker(Helper, Monitor);
            inventoryModifiedTracker = new InventoryModifiedTracker(Helper, Monitor);
            inventoryExchangeTracker = new InventoryExchangeTracker(Helper, Monitor, moneyChangedTracker, inventoryModifiedTracker);
            buildingPurchasedTracker = new BuildingPurchasedTracker(Helper, Monitor, inventoryExchangeTracker);
            houseUpgradePurchasedTracker = new HouseUpgradePurchasedTracker(Helper, Monitor, inventoryExchangeTracker);
            toolUpgradePurchasedTracker = new ToolUpgradePurchasedTracker(Helper, Monitor, inventoryExchangeTracker);
            farmAnimalPurchasedTracker = new FarmAnimalPurchasedTracker(Helper, Monitor, inventoryExchangeTracker);
            shippingBinItemsSoldTracker = new ShippingBinItemsSoldTracker(Helper, Monitor, moneyChangedTracker);

            consoleCommands = new ConsoleCommands(this);
            debugPrinter = new DebugPrinter(this);

            inventoryExchangeTracker.Fired += OnInventoryExchanged;
            buildingPurchasedTracker.Fired += OnEvent;
            houseUpgradePurchasedTracker.Fired += OnEvent;
            toolUpgradePurchasedTracker.Fired += OnEvent;
            farmAnimalPurchasedTracker.Fired += OnEvent;
            shippingBinItemsSoldTracker.Fired += OnEvent;

            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnInventoryExchanged(object sender, InventoryExchangeEventArgs e)
        {
            lastExchange = new Data<InventoryExchangeEventArgs>(Game1.ticks, e);
        }

        private void OnEvent(object sender, MoneyChangedEventArgs e)
        {
            AddTransaction(e);

            lastEvent = new Data<MoneyChangedEventArgs>(Game1.ticks, e);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (lastExchange is null)
                return;
            
            if (lastExchange.ticks >= Game1.ticks)
                return;
            
            if (lastEvent != null && lastExchange.ticks <= lastEvent.ticks)
                return;
            
            AddTransaction(lastExchange.data);

            lastExchange = null;
            lastEvent = null;
        }

        private void AddTransaction(MoneyChangedEventArgs e)
        {
            if (!Helper.ShouldTrack(e.Player))
                return;

            List<string> notes = new List<string>();

            // Handle InventoryModifications
            if (e is InventoryExchangeEventArgs inventoryExchangeEventArgs && inventoryExchangeEventArgs.InventoryModifications != null)
            {
                foreach (var value in inventoryExchangeEventArgs.InventoryModifications)
                {
                    (string Name, int Amount) change = (null, 0);

                    // Item added
                    if (value.OldItem is null && value.NewItem != null)
                        change = (value.NewItem.DisplayName, +value.NewStack);
                    // Item removed
                    else if (value.OldItem != null && value.NewItem is null)
                        change = (value.OldItem.DisplayName, -value.OldStack);
                    // Item stack changed
                    else if (value.OldItem == value.NewItem)
                        change = (value.NewItem.DisplayName, value.NewStack - value.OldStack);

                    // Test make sure change is valid.
                    if (change.Name is null || change.Amount == 0)
                        continue;

                    notes.Add($"'{change.Name}' {change.Amount.ToString("+#,#;-#,#")}");
                }
            }

            // Handle BuildingsPurchased
            if (e is BuildingPurchasedEventArgs buildingPurchasedEventArgs && buildingPurchasedEventArgs.BuildingsPurchased != null)
            {
                foreach (var value in buildingPurchasedEventArgs.BuildingsPurchased)
                {
                    notes.Add($"Purchased '{value.buildingType.Value}'");
                }
            }

            // Handle ShippedItems
            if (e is ShippingBinItemsSoldEventArgs shippingBinItemsSoldEventArgs && shippingBinItemsSoldEventArgs.ShippedItems != null)
            {
                foreach (var value in shippingBinItemsSoldEventArgs.ShippedItems)
                {
                    notes.Add($"Shipped '{value.DisplayName}' x{value.Stack}");
                }
            }

            // Handle PurchasedAnimal
            if (e is FarmAnimalPurchasedEventArgs farmAnimalPurchasedEventArgs && farmAnimalPurchasedEventArgs.PurchasedAnimal != null)
            {
                notes.Add($"Purchased '{farmAnimalPurchasedEventArgs.PurchasedAnimal.displayType}'");
            }

            e.Player.AddTransaction(new Transaction
            {
                BeforeMoney = e.BeforeMoney,
                AfterMoney = e.AfterMoney,
                notes = notes,
            });
        }

        private bool IsEmpty<T>(IEnumerable<T> e)
        {
            if (e is null)
                return true;

            foreach (var v in e)
                return false;

            return true;
        }
    }
}