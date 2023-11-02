using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using OGJTransactions.Framework.Events;
using Netcode;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detects when a player purchases a house upgrade from Robin.
    /// </summary>
    public class HouseUpgradePurchasedTracker : Tracker<HouseUpgradePurchasedEventArgs>
    {
        private readonly Dictionary<Farmer, Data<object>> lastDUHU = new Dictionary<Farmer, Data<object>>();
        private readonly Dictionary<Farmer, Data<InventoryExchangeEventArgs>> lastExchange = new Dictionary<Farmer, Data<InventoryExchangeEventArgs>>();

        public HouseUpgradePurchasedTracker(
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
            farmer.daysUntilHouseUpgrade.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFarmer_daysUntilHouseUpgradeChanged(farmer, oldValue, newValue);
            };
        }
        
        private void OnFarmer_daysUntilHouseUpgradeChanged(Farmer farmer, int oldValue, int newValue)
        {
            // only check for increases
            if (newValue - oldValue <= 0)
                return;

            lastDUHU[farmer] = new Data<object>(Game1.ticks, null);
        }

        private void OnInventoryExchange(object sender, InventoryExchangeEventArgs args)
        {
            lastExchange[args.Player] = new Data<InventoryExchangeEventArgs>(Game1.ticks, args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach(Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!lastDUHU.ContainsKey(farmer))
                    continue;
                if (!lastExchange.ContainsKey(farmer))
                    continue;

                // ticks are slightly offset in multiplayer so we make sure to check that
                if (lastDUHU[farmer].ticks + 1 != lastExchange[farmer].ticks && lastDUHU[farmer].ticks != lastExchange[farmer].ticks)
                    continue;

                OnFired(new HouseUpgradePurchasedEventArgs(
                    Player: farmer,
                    AfterMoney: lastExchange[farmer].data.AfterMoney,
                    BeforeMoney: lastExchange[farmer].data.BeforeMoney,
                    InventoryModifications: lastExchange[farmer].data.InventoryModifications));

                lastDUHU.Remove(farmer);
                lastExchange.Remove(farmer);
            }
        }
    }
}
