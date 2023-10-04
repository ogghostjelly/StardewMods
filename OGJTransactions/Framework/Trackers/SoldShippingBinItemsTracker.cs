using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;
using Netcode;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c>'s shipping bin items are sold at the end of the day.
    /// </summary>
    public class SoldShippingBinItemsTracker : Tracker<SoldShippingBinItemsEventArgs>
    {
        private readonly HashSet<Farmer> hasSubscribed = new HashSet<Farmer>();
        private (int Ticks, IEnumerable<Item> Data) lastDay;
        private (int Ticks, MoneyChangedEventArgs Data) lastMoney;
        private (int Ticks, object Data) lastShip;

        public SoldShippingBinItemsTracker(IModHelper Helper, IMonitor Monitor, MoneyChangedTracker moneyChangedTracker)
            : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
            Helper.Events.GameLoop.DayEnding += OnDayEnding;
            Helper.Events.GameLoop.Saving += OnSaving;
            moneyChangedTracker.Fired += OnMoneyChanged;
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            var sharedShippingBin = Helper.Reflection.GetField<NetCollection<Item>>(Game1.getFarm(), "sharedShippingBin").GetValue();
            sharedShippingBin.OnValueAdded += (value) => OnShippingBinChanged();
            sharedShippingBin.OnValueRemoved += (value) => OnShippingBinChanged();
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (hasSubscribed.Contains(farmer))
                    continue;

                farmer.personalShippingBin.OnValueAdded += (value) => OnShippingBinChanged();
                farmer.personalShippingBin.OnValueRemoved += (value) => OnShippingBinChanged();

                hasSubscribed.Add(farmer);
            }
        }

        private void OnDayEnding(object sender, DayEndingEventArgs args)
        {
            List<Item> shippingBin = new List<Item>();

            foreach (Farmer farmer in Game1.getOnlineFarmers())
                shippingBin.AddRange(farmer.personalShippingBin);

            if (!Game1.MasterPlayer.useSeparateWallets)
                shippingBin.AddRange(Game1.getFarm().getShippingBin(Game1.MasterPlayer));

            lastDay = (Game1.ticks, shippingBin);
        }

        private void OnShippingBinChanged()
        {
            lastShip = (Game1.ticks, null);
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney = (Game1.ticks, args);
        }

        private void OnSaving(object sender, SavingEventArgs e)
        {
            if (lastDay.Ticks != Game1.ticks)
                return;
            if (lastShip.Ticks != Game1.ticks)
                return;
            if (lastMoney.Ticks != Game1.ticks)
                return;

            // If ShippingBin is not empty, then return
            foreach (Farmer farmer in Game1.getOnlineFarmers())
                if (farmer.personalShippingBin.Count > 0)
                    return;
            if (!Game1.MasterPlayer.useSeparateWallets)
                if (Game1.getFarm().getShippingBin(Game1.MasterPlayer).Count > 0)
                    return;

            OnFired(new SoldShippingBinItemsEventArgs(
                Player: lastMoney.Data.Player,
                AfterMoney: lastMoney.Data.AfterMoney,
                BeforeMoney: lastMoney.Data.BeforeMoney,
                ShippedItems: lastDay.Data));
        }
    }
}
