using StardewModdingAPI;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Models;
using OGJTransactions.Framework.Events;
using StardewModdingAPI.Events;
using StardewValley;
using System.Linq;


namespace OGJTransactions
{
    internal sealed class ModEntry : Mod
    {
        private class DecayingData
        {
            public uint maxTicksLeft;
            public uint ticksLeft;
            public uint regenAmount;
            public readonly Transaction transaction;

            public DecayingData(uint ticksLeft, uint regenAmount, Transaction transaction)
            {
                this.maxTicksLeft = ticksLeft;
                this.ticksLeft = ticksLeft;
                this.regenAmount = regenAmount;
                this.transaction = transaction;
            }

            public bool IsDead()
                => this.ticksLeft <= 0;

            public bool IsValid()
                => this.transaction.NewMoney - this.transaction.OldMoney != 0;

            public void Regen()
            {
                this.ticksLeft = Math.Min(this.maxTicksLeft, this.ticksLeft + this.regenAmount);
            }

            public bool Handle(Farmer player, IMonitor Monitor)
            {
                if (this.IsDead())
                {
                    if (this.IsValid())
                    {
                        Monitor.Log($"{player.Name} made a transaction!", LogLevel.Info);
                        foreach (string str in this.transaction.RepresentAsString())
                            Monitor.Log(str, LogLevel.Info);

                        TransactionUtils.AddTransaction(player, this.transaction);
                    }

                    return true;
                }

                return false;
            }
        }

        private Farmer latestData;

        private Dictionary<Farmer, DecayingData> data
            = new Dictionary<Farmer, DecayingData>();

        public override void Entry(IModHelper helper)
        {
            FarmerInitializer.Initialize(Helper);
            ConsoleCommands.Initialize(Helper, Monitor);
            TransactionUtils.Initialize(Helper, Monitor);

            new MoneyChangedTracker(Helper, Monitor).Fired += OnTrackerFired;
			new InventoryModifiedTracker(Helper, Monitor).Fired += OnTrackerFired;
			new BuildingListChangedTracker(Helper, Monitor).Fired += OnTrackerFired;
            new ShippingBinItemChangedTracker(Helper, Monitor).Fired += OnTrackerFired;
			new FarmAnimalsChangedTracker(Helper, Monitor).Fired += OnTrackerFired;
			new ToolBeingUpgradedChangedTracker(Helper, Monitor).Fired += OnTrackerFired;
			new DaysUntilHouseUpgradeChangedTracker(Helper, Monitor).Fired += OnTrackerFired;

            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
            Helper.Events.GameLoop.Saving += GameLoop_Saving;
        }

        void GameLoop_UpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            foreach (var key in data.Keys)
            {
                data[key].ticksLeft -= 1;
                if (data[key].Handle(key, Monitor))
                    data.Remove(key);
            }
        }

        void GameLoop_Saving(object sender, SavingEventArgs e)
        {
            foreach (var key in data.Keys)
            {
                data[key].ticksLeft = 0;
                if (data[key].Handle(key, Monitor))
                    data.Remove(key);
            }
        }


        private void OnTrackerFired<T>(object sender, T e)
        {
            if (e is DaysUntilHouseUpgradeChangedEventArgs duhuc && duhuc.NewValue > duhuc.OldValue)
            {
                Monitor.Log(duhuc.ToDebugString());

                ValidateData(duhuc.Player);

                data[duhuc.Player].transaction.UpgradedHouses
                        .Add(new HouseUpgradeInfo(duhuc.OldValue, duhuc.NewValue));

                data[duhuc.Player].Regen();
                latestData = duhuc.Player;
            } else if (e is FarmAnimalsChangedEventArgs fac)
            {
                Monitor.Log(fac.ToDebugString());

                if (latestData == null)
                    return;

                if (fac.Added)
                {
                    data[latestData].transaction.BoughtFarmAnimals
                        .Add(new FarmAnimalInfo(fac.Animal));
                }
                else
                {
                    data[latestData].transaction.SoldFarmAnimals
                        .Add(new FarmAnimalInfo(fac.Animal));
                }

                data[latestData].Regen();
            } else if (e is BuildingListChangedEventArgs blc)
            {
                Monitor.Log("Building List Changed");

                if (latestData == null)
                    return;

                data[latestData].transaction.BoughtBuildings.AddRange(
                    blc.Added.Select((value) => new BuildingInfo(value)));

                data[latestData].transaction.SoldBuildings.AddRange(
                    blc.Removed.Select((value) => new BuildingInfo(value)));

                data[latestData].Regen();
            } else if (e is InventoryModifiedEventArgs im)
            {
                Monitor.Log(im.ToDebugString());

                ValidateData(im.Player);

                if (im.QuantityChanged)
                {
                    data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.NewItem, im.OldStack, im.NewStack));
                }
                else
                {   if (im.OldItem != null)
                        data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.OldItem, im.OldStack, 0));

                    if (im.NewItem != null)
                        data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.NewItem, 0, im.NewStack));
                }
        
                data[im.Player].Regen();
                latestData = im.Player;
            } else if (e is MoneyChangedEventArgs mc)
            {
                Monitor.Log(mc.ToDebugString());

                ValidateData(mc.Player);

                if (data[mc.Player].transaction.NewMoney - data[mc.Player].transaction.OldMoney != 0)
                    return;

                data[mc.Player].transaction.OldMoney = mc.OldMoney;
                data[mc.Player].transaction.NewMoney = mc.NewMoney;

                data[mc.Player].Regen();
                latestData = mc.Player;
            } else if (e is ShippingBinItemChangedEventArgs sbic && !sbic.Added)
            {
                Monitor.Log(sbic.ToDebugString());

                ValidateData(sbic.Player);

                data[sbic.Player].transaction.SoldShippingBinItems
                    .Add(new ShippingBinItemInfo(sbic.Item));

                latestData = sbic.Player;
            } else if (e is ToolBeingUpgradedChangedEventArgs tbuc && tbuc.NewTool != null)
            {
                Monitor.Log(tbuc.ToDebugString());

                ValidateData(tbuc.Player);

                data[tbuc.Player].transaction.UpgradedTools
                    .Add(new ToolUpgradeInfo(tbuc.NewTool));

                data[tbuc.Player].Regen();
                latestData = tbuc.Player;
            }
        }

        private void ValidateData(Farmer player)
        {
            if (!data.ContainsKey(player))
            {
                data.Add(player, new DecayingData(12, 6, new Transaction()));
                Monitor.Log($"Start {player.Name} {data[player].ticksLeft}");
            }
        }
    }
}