using System;
using System.Collections.Generic;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Locations;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c> purchased a <c>FarmAnimal</c>.
    /// </summary>
    public class PurchasedFarmAnimalTracker : Tracker<PurchasedFarmAnimalEventArgs>
    {
        private (int Ticks, FarmAnimal Data) lastAnimal;

        public PurchasedFarmAnimalTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker)
            : base(Helper, Monitor)
        {
            moneyChangedTracker.Fired += OnMoneyChanged;
            Helper.Events.World.BuildingListChanged += OnBuildingListChanged;
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            foreach (GameLocation value in Game1.locations)
            {
                if (value is BuildableGameLocation location)
                {
                    foreach (Building building in location.buildings)
                    {
                        if (building.indoors.Value != null && building.indoors.Value is AnimalHouse)
                        {
                            ((AnimalHouse)building.indoors.Value).animals.OnValueAdded += OnAnimalHouseAnimalAdded;
                        }
                    }
                }
            }
        }

        private void OnBuildingListChanged(object sender, BuildingListChangedEventArgs args)
        {
            foreach (Building building in args.Added)
            {
                if (building.indoors.Value != null && building.indoors.Value is AnimalHouse)
                {
                    ((AnimalHouse)building.indoors.Value).animals.OnValueAdded += OnAnimalHouseAnimalAdded;
                }
            }
        }

        private void OnAnimalHouseAnimalAdded(long id, FarmAnimal farmAnimal)
        {
            lastAnimal = (Game1.ticks, farmAnimal);
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            if (lastAnimal.Ticks != Game1.ticks)
                return;

            OnFired(new PurchasedFarmAnimalEventArgs(
                Player: args.Player,
                AfterMoney: args.AfterMoney,
                BeforeMoney: args.BeforeMoney,
                PurchasedAnimal: lastAnimal.Data));
        }
    }
}
