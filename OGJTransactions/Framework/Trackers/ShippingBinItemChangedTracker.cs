using Netcode;
using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class ShippingBinItemChangedTracker : Tracker<ShippingBinItemChangedEventArgs>
    {
        public ShippingBinItemChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;

            FarmerInitializer.Connect(InitializeFarmer);
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            var sharedShippingBin = Helper.Reflection.GetField<NetCollection<Item>>(Game1.getFarm(), "sharedShippingBin").GetValue();
            sharedShippingBin.OnValueAdded += (value) => OnFired(null, value, true);
            sharedShippingBin.OnValueRemoved += (value) => OnFired(null, value, false);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.personalShippingBin.OnValueAdded += (value) => OnFired(farmer, value, true);
            farmer.personalShippingBin.OnValueRemoved += (value) => OnFired(farmer, value, false);
        }

        private void OnFired(Farmer player, Item item, bool added)
        {
            OnFired(new ShippingBinItemChangedEventArgs(
                player: player,
                item: item,
                added: added));
        }
    }
}
