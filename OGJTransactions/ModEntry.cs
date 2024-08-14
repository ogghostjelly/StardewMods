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
using OGJTransactions.Framework.Models.Info;
using OGJTransactions.Framework.Utils;


/*
 * [12:10:39 ERROR OGJTransactions] This mod failed in the Multiplayer.PeerDisconnected event. Technical details: 
NullReferenceException: Object reference not set to an instance of an object.
   at OGJTransactions.Framework.TrackerUtils.HasThisMod(IModHelper helper, Farmer farmer) in /home/johnny/Desktop/Git/MonoDevelop/StardewMods/OGJTransactions/Framework/TrackerUtils.cs:line 80
   at OGJTransactions.Framework.TrackerUtils.UpdateMasterTracker(IModHelper helper) in /home/johnny/Desktop/Git/MonoDevelop/StardewMods/OGJTransactions/Framework/TrackerUtils.cs:line 43
   at OGJTransactions.Framework.TrackerUtils.<>c__DisplayClass2_0.<GetMasterTracker>b__2(Object sender, PeerDisconnectedEventArgs e) in /home/johnny/Desktop/Git/MonoDevelop/StardewMods/OGJTransactions/Framework/TrackerUtils.cs:line 24
   at StardewModdingAPI.Framework.Events.ManagedEvent`1.Raise(TEventArgs args) in SMAPI\Framework\Events\ManagedEvent.cs:line 101

 * 
 * see contributions to shipping bin
 * getting cat breaks it
 * backpack upgrade says sell and buy everything
 * accept mail tracker get money
*/


namespace OGJTransactions
{
    internal static class Debug
    {
        public static IModHelper Helper;
        public static IMonitor Monitor;

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;
        }
    }

    internal sealed class ModEntry : Mod
    {
        private class DecayingData
        {
            private readonly IModHelper Helper;

            public uint maxTicksLeft;
            public uint ticksLeft;
            public uint regenAmount;
            public readonly Transaction transaction;

            public DecayingData(IModHelper helper, uint ticksLeft, uint regenAmount, Transaction transaction)
            {
                this.Helper = helper;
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
                        this.transaction.OnAdding(Helper, player);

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
            ShopUtils.Initialize(Helper, Monitor);
            Debug.Initialize(Helper, Monitor);
            FarmerInitializer.Initialize(Helper);
            ConsoleCommands.Initialize(Helper, Monitor);
            TransactionUtils.Initialize(ModManifest.UniqueID, Helper, Monitor);

            new MoneyChangedTracker(Helper, Monitor).Fired += OnMoneyChanged;
            new FarmerInventoryChangedTracker(Helper, Monitor).Fired += OnInventoryModified;
            new BuildingListChangedTracker(Helper, Monitor).Fired += OnBuildingListChanged;
            new ShippingBinItemChangedTracker(Helper, Monitor).Fired += OnShippingBinItemChanged;
            new FarmAnimalsChangedTracker(Helper, Monitor).Fired += OnFarmAnimalsChanged;
            new ToolBeingUpgradedChangedTracker(Helper, Monitor).Fired += OnToolBeingUpgradedChanged;
            new DaysUntilHouseUpgradeChangedTracker(Helper, Monitor).Fired += OnDaysUntilHouseUpgraded;
            new QuestClaimedTracker(Helper, Monitor).Fired += OnQuestClaimed;
            new ShopStockChangedTracker(Helper, Monitor).Fired += OnStockChanged;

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

        private void OnQuestClaimed(object sender, QuestClaimedEventArgs e)
        {
            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.ClaimedQuests
                    .Add(new QuestInfo(e.Quest));

                return true;
            });
        }

        private void OnStockChanged(object sender, ShopStockChangedEventArgs e)
        {
            OnGenericEvent((value) =>
            {
                var difference = e.GetDifference();

                foreach (var (key, val) in difference.Added)
                {
                
                    value.transaction.ShopPurchases.Add(new ShopStockChangeInfo(
                        shopId: e.ShopId,
                        salable: key,
                        oldValue: null,
                        newValue: val));
                }

                foreach (var (key, val) in difference.Removed)
                {
                    value.transaction.ShopPurchases.Add(new ShopStockChangeInfo(
                        shopId: e.ShopId,
                        salable: key,
                        oldValue: val,
                        newValue: null));
                }

                foreach (var (key, oldValue, newValue) in difference.Changed)
                {
                    value.transaction.ShopPurchases.Add(new ShopStockChangeInfo(
                        shopId: e.ShopId,
                        salable: key,
                        oldValue: oldValue,
                        newValue: newValue));
                }

                return false;
            });
        }

        private void OnDaysUntilHouseUpgraded(object sender, DaysUntilHouseUpgradeChangedEventArgs e)
        {
            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.UpgradedHouses
                    .Add(new HouseUpgradeInfo(e.OldValue, e.NewValue));

                return true;
            });
        }

        private void OnFarmAnimalsChanged(object sender, FarmAnimalsChangedEventArgs e)
        {
            OnGenericEvent((value) =>
            {
                if (e.Added)
                {
                    value.transaction.BoughtFarmAnimals
                        .Add(new FarmAnimalInfo(e.Animal));
                }
                else
                {
                    value.transaction.SoldFarmAnimals
                        .Add(new FarmAnimalInfo(e.Animal));
                }

                return true;
            });
        }

        private void OnBuildingListChanged(object sender, BuildingListChangedEventArgs e)
        {
            OnGenericEvent((value) =>
            {
                value.transaction.BoughtBuildings.AddRange(
                e.Added.Select((v) => new BuildingInfo(v)));

                value.transaction.SoldBuildings.AddRange(
                    e.Removed.Select((v) => new BuildingInfo(v)));

                return true;
            });
        }

        private void OnInventoryModified(object sender, FarmerInventoryChangedEventArgs e)
        {
            OnFarmerEvent(e.Player, (value) =>
            {
                if (e.QuantityChanged)
                {
                    if (e.OldStack != e.NewStack)
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.NewItem, e.OldStack, e.NewStack));
                }
                else
                {
                    if (e.OldItem != null && e.OldItem.Stack != 0)
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.OldItem, e.OldStack, 0));

                    if (e.NewItem != null && e.NewItem.Stack != 0)
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.NewItem, 0, e.NewStack));
                }

                return true;
            });
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs e)
        {
            bool action(DecayingData value)
            {
                if (value.transaction.NewMoney - value.transaction.OldMoney != 0)
                {
                    value.transaction.OldMoney = Math.Min(e.OldMoney, value.transaction.OldMoney);
                    value.transaction.NewMoney = Math.Max(e.NewMoney, value.transaction.NewMoney);
                }
                else
                {
                    value.transaction.OldMoney = e.OldMoney;
                    value.transaction.NewMoney = e.NewMoney;
                }

                return true;
            }

            if (e.Player != null)
            {
                OnFarmerEvent(e.Player, action);
            }
            else
            {
                OnGenericEvent(action);
            }
        }

        private void OnShippingBinItemChanged(object sender, ShippingBinItemChangedEventArgs e)
        {
            bool action(DecayingData value)
            {
                value.transaction.SoldShippingBinItems
                    .Add(new ShippingBinItemInfo(e.Item));

                return true;
            }

            if (e.Player != null)
            {
                OnFarmerEvent(e.Player, action);
            }
            else
            {
                OnGenericEvent(action);
            }
        }

        private void OnToolBeingUpgradedChanged(object sender, ToolBeingUpgradedChangedEventArgs e)
        {
            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.UpgradedTools
                    .Add(new ToolUpgradeInfo(e.NewTool));

                return true;
            });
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
            => new DecayingData(Helper, 6, 6, new Transaction());
    }
}