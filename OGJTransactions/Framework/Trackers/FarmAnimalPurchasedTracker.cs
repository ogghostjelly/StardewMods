using System.Collections.Generic;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Locations;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    public class FarmAnimalPurchasedTracker : Tracker<FarmAnimalPurchasedEventArgs>
    {
        private Dictionary<Farmer, Data<InventoryExchangeEventArgs>> lastExchange = new Dictionary<Farmer, Data<InventoryExchangeEventArgs>>();
        private Data<FarmAnimal> lastAnimal;

        public FarmAnimalPurchasedTracker(
            IModHelper Helper,
            IMonitor Monitor,
            InventoryExchangeTracker inventoryExchangeTracker)
            : base(Helper, Monitor)
        {
            inventoryExchangeTracker.Fired += OnInventoryExchange;
            Helper.Events.World.LocationListChanged += OnLocationListChanged;
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        #region Connect OnAnimalHouseAdded
        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            Utility.ForAllLocations((location) =>
            {
                if (location is AnimalHouse)
                {
                    ((AnimalHouse)location).animals.OnValueAdded += OnAnimalHouseAnimalAdded;
                }
            }); 
        }

        private void OnLocationListChanged(object sender, LocationListChangedEventArgs args)
        {
            foreach (GameLocation location in args.Added)
            {
                if (location is AnimalHouse)
                {
                    ((AnimalHouse)location).animals.OnValueAdded += OnAnimalHouseAnimalAdded;
                }
            }
        }
        #endregion

        private void OnInventoryExchange(object sender, InventoryExchangeEventArgs args)
        {
            lastExchange[args.Player] = new Data<InventoryExchangeEventArgs>(Game1.ticks, args);
        }

        private void OnAnimalHouseAnimalAdded(long id, FarmAnimal farmAnimal)
        {
            lastAnimal = new Data<FarmAnimal>(Game1.ticks, farmAnimal);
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
                if (lastAnimal == null)
                    continue;
                // lastAnimal ticks are offset by 13
                if ((lastAnimal.ticks - lastExchange[farmer].ticks) > 13)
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

                OnFired(new FarmAnimalPurchasedEventArgs(
                    Player: farmer,
                    AfterMoney: lastExchange[farmer].data.AfterMoney,
                    BeforeMoney: lastExchange[farmer].data.BeforeMoney,
                    InventoryModifications: lastExchange[farmer].data.InventoryModifications,
                    PurchasedAnimal: lastAnimal.data));

                lastExchange.Remove(farmer);
                lastAnimal = null;
            }
        }
    }
}
