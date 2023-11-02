using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detects when a player purchases a tool upgrade from clint.
    /// </summary>
    public class ToolUpgradePurchasedTracker : Tracker<ToolUpgradePurchasedEventArgs>
    {
        private readonly Dictionary<Farmer, Data<object>> lastDLFT = new Dictionary<Farmer, Data<object>>();
        private readonly Dictionary<Farmer, Data<InventoryExchangeEventArgs>> lastExchange = new Dictionary<Farmer, Data<InventoryExchangeEventArgs>>();

        public ToolUpgradePurchasedTracker(
            IModHelper Helper,
            IMonitor Monitor,
            InventoryExchangeTracker inventoryExchangeTracker)
            : base(Helper, Monitor)
        {
            inventoryExchangeTracker.Fired += OnInventoryExchange;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
            Helper.ConnectFarmerInitialize(InitializeFarmer);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.daysLeftForToolUpgrade.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFarmer_daysLeftForToolUpgradeChanged(farmer, oldValue, newValue);
            };
        }
        
        private void OnFarmer_daysLeftForToolUpgradeChanged(Farmer farmer, int oldValue, int newValue)
        {
            // only check for increases
            if (newValue - oldValue <= 0)
                return;

            lastDLFT[farmer] = new Data<object>(Game1.ticks, null);
        }

        private void OnInventoryExchange(object sender, InventoryExchangeEventArgs args)
        {
            lastExchange[args.Player] = new Data<InventoryExchangeEventArgs>(Game1.ticks, args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!lastDLFT.ContainsKey(farmer))
                    continue;
                if (!lastExchange.ContainsKey(farmer))
                    continue;

                // ticks are slightly offset in multiplayer so we make sure to check that
                if (lastDLFT[farmer].ticks + 1 != lastExchange[farmer].ticks && lastDLFT[farmer].ticks != lastExchange[farmer].ticks)
                    continue;

                OnFired(new ToolUpgradePurchasedEventArgs(
                    Player: farmer,
                    AfterMoney: lastExchange[farmer].data.AfterMoney,
                    BeforeMoney: lastExchange[farmer].data.BeforeMoney,
                    InventoryModifications: lastExchange[farmer].data.InventoryModifications));

                lastDLFT.Remove(farmer);
                lastExchange.Remove(farmer);
            }
        }
    }
}
