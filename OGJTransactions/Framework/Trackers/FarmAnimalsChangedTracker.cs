using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using OGJTransactions.Framework.Utils;

namespace OGJTransactions.Framework.Trackers
{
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
