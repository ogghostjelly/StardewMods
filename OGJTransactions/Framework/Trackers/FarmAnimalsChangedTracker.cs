using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using System;

namespace OGJTransactions.Framework.Trackers
{
    public class FarmAnimalsChangedEventArgs : TrackerEventArgs
    {
        /// <summary>The location which changed.</summary>
        public readonly GameLocation Location;

        /// <summary>The animal added/removed to the location.</summary>
        public readonly FarmAnimal Animal;

        /// <summary>Wether the animal was added or removed.</summary>
        public readonly bool Added;

        /// <summary>Whether this is the location containing the local player.</summary>
        public bool IsCurrentLocation => Location == Game1.player?.currentLocation;

        public FarmAnimalsChangedEventArgs(
            GameLocation location,
            FarmAnimal animal,
            bool added)
        {
            this.Location = location;
            this.Animal = animal;
            this.Added = added;
        }

        public override string ToDebugString() => $"Farm animal '{this.Animal?.Name}' {(this.Added ? "added to" : "removed from")} '{this.Location?.Name}'";
    }

    public class FarmAnimalsChangedTracker : Tracker<FarmAnimalsChangedEventArgs>
    {
        public FarmAnimalsChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.World.LocationListChanged += OnLocationListChanged;
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            Utility.ForEachLocation((location) =>
            {
                if (location is AnimalHouse)
                {
                    ((AnimalHouse)location).animals.OnValueAdded += (key, value) => OnFired(location, value, true);
                    ((AnimalHouse)location).animals.OnValueRemoved += (key, value) => OnFired(location, value, false);
                }

                return true;
            });
        }

        private void OnLocationListChanged(object sender, LocationListChangedEventArgs args)
        {
            foreach (GameLocation location in args.Added)
            {
                if (location is AnimalHouse)
                {
                    ((AnimalHouse)location).animals.OnValueAdded += (key, value) => OnFired(location, value, true);
                    ((AnimalHouse)location).animals.OnValueRemoved += (key, value) => OnFired(location, value, false);
                }
            }
        }

        private void OnFired(GameLocation location, FarmAnimal animal, bool added)
        {
            OnFired(new FarmAnimalsChangedEventArgs(
                location: location,
                animal: animal,
                added: added));
        }
    }
}
