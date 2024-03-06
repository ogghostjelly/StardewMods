using StardewModdingAPI;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework;
using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Models;
using OGJTransactions.Framework.Events;
using StardewModdingAPI.Events;
using StardewValley;
using System.Linq;
using Newtonsoft.Json;

// All shop state is handled in the menu. WTF
// AND SHOP MENUS ARE CLIENT ONLY!! WHYYY
// Try patching the GetStock Utility methods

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
                        Monitor.Log($"{this.transaction.Time.ToFullString()}", LogLevel.Info);
                        foreach (string str in this.transaction.GetNotes())
                            Monitor.Log(str, LogLevel.Info);
                        
                        TransactionUtils.AddTransaction(player, this.transaction);
                    }

                    return true;
                }

                return false;
            }
        }

        private DecayingData genericData;
        private Farmer genericOwner;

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
            Helper.Events.GameLoop.ReturnedToTitle += GameLoop_ReturnedToTitle;
        }

        void TickHandle(Action<DecayingData> action)
        {
            if (!Context.IsWorldReady)
            {
                return;
            }

            foreach (var key in data.Keys)
            {
                action(data[key]);
                if (data[key].Handle(key, Monitor))
                {
                    data.Remove(key);
                    if (genericOwner == key)
                    {
                        genericOwner = null;
                        genericData = null;
                    }
                }
            }

            if (genericOwner == null && genericData != null)
            {
                action(genericData);
                if (genericData.Handle(Game1.MasterPlayer, Monitor))
                {
                    genericOwner = null;
                    genericData = null;
                }
            }
        }

        void GameLoop_UpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            TickHandle((obj) =>
            {
                obj.ticksLeft -= 1;
            });
        }

        void GameLoop_Saving(object sender, SavingEventArgs e)
        {
            TickHandle((obj) =>
            {
                obj.ticksLeft = 0;
            });
        }

        void GameLoop_ReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
        {
            genericData = null;
            genericOwner = null;
            data.Clear();
        }


        private void OnTrackerFired<T>(object sender, T e)
        {
            if (e is DaysUntilHouseUpgradeChangedEventArgs duhuc && duhuc.NewValue > duhuc.OldValue)
            {
                OnFarmerEvent(duhuc.Player, (value) =>
                {
                    data[duhuc.Player].transaction.UpgradedHouses
                        .Add(new HouseUpgradeInfo(duhuc.OldValue, duhuc.NewValue));

                    return true;
                });
            } else if (e is FarmAnimalsChangedEventArgs fac)
            {
                OnGenericEvent((value) =>
                {
                    if (fac.Added)
                    {
                        value.transaction.BoughtFarmAnimals
                            .Add(new FarmAnimalInfo(fac.Animal));
                    }
                    else
                    {
                        value.transaction.SoldFarmAnimals
                            .Add(new FarmAnimalInfo(fac.Animal));
                    }

                    return true;
                });
            } else if (e is BuildingListChangedEventArgs blc)
            {
                OnGenericEvent((value) =>
                {
                    value.transaction.BoughtBuildings.AddRange(
                    blc.Added.Select((v) => new BuildingInfo(v)));

                    value.transaction.SoldBuildings.AddRange(
                        blc.Removed.Select((v) => new BuildingInfo(v)));

                    return true;
                });
            } else if (e is InventoryModifiedEventArgs im)
            {
                OnFarmerEvent(im.Player, (value) =>
                {
                    if (im.QuantityChanged)
                    {
                        if (im.OldStack != im.NewStack)
                            data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.NewItem, im.OldStack, im.NewStack));
                    }
                    else
                    {
                        if (im.OldItem != null && im.OldItem.Stack != 0)
                            data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.OldItem, im.OldStack, 0));

                        if (im.NewItem != null && im.NewItem.Stack != 0)
                            data[im.Player].transaction.InventoryInfo.Add(new InventoryItemInfo(im.NewItem, 0, im.NewStack));
                    }

                    return true;
                });
            } else if (e is MoneyChangedEventArgs mc)
            {
                bool action(DecayingData value)
                {
                    if (value.transaction.NewMoney - value.transaction.OldMoney != 0)
                    {
                        value.transaction.OldMoney = Math.Min(mc.OldMoney, value.transaction.OldMoney);
                        value.transaction.NewMoney = Math.Max(mc.NewMoney, value.transaction.NewMoney);
                    }
                    else
                    {
                        value.transaction.OldMoney = mc.OldMoney;
                        value.transaction.NewMoney = mc.NewMoney;
                    }

                    return true;
                }

                if (mc.Player != null)
                {
                    OnFarmerEvent(mc.Player, action);
                }
                else
                {
                    OnGenericEvent(action);
                }
            } else if (e is ShippingBinItemChangedEventArgs sbic && !sbic.Added)
            {
                bool action(DecayingData value)
                {
                    value.transaction.SoldShippingBinItems
                        .Add(new ShippingBinItemInfo(sbic.Item));

                    return true;
                }

                if (sbic.Player != null)
                {
                    OnFarmerEvent(sbic.Player, action);
                }
                else
                {
                    OnGenericEvent(action);
                }
            } else if (e is ToolBeingUpgradedChangedEventArgs tbuc && tbuc.NewTool != null)
            {
                OnFarmerEvent(tbuc.Player, (value) =>
                {
                    value.transaction.UpgradedTools
                        .Add(new ToolUpgradeInfo(tbuc.NewTool));

                    return true;
                });
            }
        }

        private void OnFarmerEvent(Farmer player, Func<DecayingData, bool> action)
        {
            if (!TrackerUtils.ShouldTrack(Helper, player))
                return;

            if (!data.ContainsKey(player))
            {
                if (genericOwner == null)
                {
                    if (genericData == null)
                    {
                        genericData = CreateDecayingData();
                    }

                    data.Add(player, genericData);
                    genericOwner = player;
                }
                else
                {
                    data.Add(player, CreateDecayingData());
                }
            }

            if (action(data[player]))
            {
                data[player].Regen();
            }

        }

        private void OnGenericEvent(Func<DecayingData, bool> action)
        {
            if (genericData == null)
                genericData = CreateDecayingData();

            if (action(genericData))
            {
                genericData.Regen();
            }
        }

        private DecayingData CreateDecayingData()
            => new DecayingData(6, 6, new Transaction());
    }
}