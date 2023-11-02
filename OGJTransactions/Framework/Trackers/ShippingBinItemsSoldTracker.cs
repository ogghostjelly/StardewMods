using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;
using Netcode;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c>s shipping bin items are sold at the end of the day.
    /// Only fires for <c>Game1.MasterPlayer</c> when using shared money.
    /// </summary>
    public class ShippingBinItemsSoldTracker : Tracker<ShippingBinItemsSoldEventArgs>
    {
        private readonly Dictionary<Farmer, Data<IEnumerable<Item>>> lastDay = new Dictionary<Farmer, Data<IEnumerable<Item>>>();
        private readonly Dictionary<Farmer, Data<MoneyChangedEventArgs>> lastMoney = new Dictionary<Farmer, Data<MoneyChangedEventArgs>>();
        private readonly Dictionary<Farmer, Data<object>> lastShip = new Dictionary<Farmer, Data<object>>();

        public ShippingBinItemsSoldTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker)
            : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
            Helper.Events.GameLoop.DayEnding += OnDayEnding;
            Helper.Events.GameLoop.Saving += OnSaving;
            moneyChangedTracker.Fired += OnMoneyChanged;

            Helper.ConnectFarmerInitialize(InitializeFarmer);
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            var sharedShippingBin = Helper.Reflection.GetField<NetCollection<Item>>(Game1.getFarm(), "sharedShippingBin").GetValue();
            sharedShippingBin.OnValueAdded += (value) => OnShippingBinChanged(Game1.MasterPlayer);
            sharedShippingBin.OnValueRemoved += (value) => OnShippingBinChanged(Game1.MasterPlayer);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.personalShippingBin.OnValueAdded += (value) => OnShippingBinChanged(farmer);
            farmer.personalShippingBin.OnValueRemoved += (value) => OnShippingBinChanged(farmer);
        }

        private void OnDayEnding(object sender, DayEndingEventArgs args)
        {
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                // Create a duplicate of shipping bin.
                List<Item> data = new List<Item>();
                data.AddRange(Game1.getFarm().getShippingBin(farmer));
                lastDay[farmer] = new Data<IEnumerable<Item>>(Game1.ticks, data);
            }
        }

        private void OnShippingBinChanged(Farmer farmer)
        {
            lastShip[farmer] = new Data<object>(Game1.ticks, null);
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney[args.Player] = new Data<MoneyChangedEventArgs>(Game1.ticks, args);
        }

        private void OnSaving(object sender, SavingEventArgs e)
        {
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                // If using shared money only work on MasterPlayer
                if (!Game1.player.useSeparateWallets && (farmer != Game1.MasterPlayer))
                    continue;

                // Make sure ticks match
                if (!lastDay.ContainsKey(farmer))
                    continue;
                if (!lastShip.ContainsKey(farmer))
                    continue;
                if (!lastMoney.ContainsKey(farmer))
                    continue;

                if (lastDay[farmer].ticks != lastShip[farmer].ticks)
                    continue;
                if (lastShip[farmer].ticks != lastMoney[farmer].ticks)
                    continue;
                if (lastMoney[farmer].ticks != lastDay[farmer].ticks)
                    continue;
                
                // If shipping bin is still full then continue.
                if (Game1.getFarm().getShippingBin(Game1.player).Count > 0)
                    continue;

                OnFired(new ShippingBinItemsSoldEventArgs(
                    Player: farmer,
                    AfterMoney: lastMoney[farmer].data.AfterMoney,
                    BeforeMoney: lastMoney[farmer].data.BeforeMoney,
                    ShippedItems: lastDay[farmer].data));

                lastDay.Remove(farmer);
                lastShip.Remove(farmer);
                lastMoney.Remove(farmer);
            }
        }
    }
}
