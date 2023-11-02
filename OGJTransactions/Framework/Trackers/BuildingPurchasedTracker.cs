using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;

// incorrect stuff when shared money
namespace OGJTransactions.Framework.Trackers
{
    public class BuildingPurchasedTracker : Tracker<BuildingPurchasedEventArgs>
    {
        private readonly Dictionary<Farmer, Data<InventoryExchangeEventArgs>> lastExchange = new Dictionary<Farmer, Data<InventoryExchangeEventArgs>>();
        private Data<BuildingListChangedEventArgs> lastBuilding;

        public BuildingPurchasedTracker(
            IModHelper Helper,
            IMonitor Monitor,
            InventoryExchangeTracker inventoryExchangeTracker)
            : base(Helper, Monitor)
        {
            inventoryExchangeTracker.Fired += OnInventoryExchange;
            Helper.Events.World.BuildingListChanged += OnBuildingListChanged;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnInventoryExchange(object sender, InventoryExchangeEventArgs args)
        {
            lastExchange[args.Player] = new Data<InventoryExchangeEventArgs>(Game1.ticks, args);
        }

        private void OnBuildingListChanged(object sender, BuildingListChangedEventArgs args)
        {
            lastBuilding = new Data<BuildingListChangedEventArgs>(Game1.ticks, args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            bool usingSharedWallets = !Game1.player.useSeparateWallets;
            HashSet<Farmer> hasInventory = new HashSet<Farmer>();
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (lastExchange.ContainsKey(farmer) && lastExchange[farmer].data.InventoryModifications != null)
                {
                    // Only add if InventoryModifications has at least 1 item.
                    foreach (var v in lastExchange[farmer].data.InventoryModifications)
                    {
                        hasInventory.Add(farmer);
                        break;
                    }
                }
            }

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!lastExchange.ContainsKey(farmer))
                    continue;
                if (lastBuilding == null)
                    continue;
                if (lastExchange[farmer].ticks != lastBuilding.ticks)
                    continue;

                // If using shared wallets
                if (usingSharedWallets)
                {
                    // if no one had inventory data then only pass on master player
                    if (hasInventory.Count == 0 && farmer != Game1.MasterPlayer)
                        continue;
                    // if someone had inventory data then only pass if had inventory data
                    if (hasInventory.Count > 0 && !hasInventory.Contains(farmer))
                        continue;
                }

                OnFired(new BuildingPurchasedEventArgs(
                    Player: farmer,
                    AfterMoney: lastExchange[farmer].data.AfterMoney,
                    BeforeMoney: lastExchange[farmer].data.BeforeMoney,
                    InventoryModifications: lastExchange[farmer].data.InventoryModifications,
                    BuildingsPurchased: lastBuilding.data.Added));

                lastExchange.Remove(farmer);
                lastBuilding = null;
            }
        }
    }
}
