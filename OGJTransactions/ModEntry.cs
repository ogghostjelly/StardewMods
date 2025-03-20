using StardewModdingAPI;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework;
using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Models;
using StardewModdingAPI.Events;
using StardewValley;
using System.Linq;
using OGJTransactions.Framework.Models.Info;
using OGJTransactions.Framework.Utils;
using StardewValley.Constants;


/*
TODO playtest (beachnightmarket is probably not well tested)
TODO track -> store -> extrapolate (refactor)
TODO detect receiver when sending money
*/


namespace OGJTransactions
{
    internal static class Debug
    {
        public static bool EventLoggingEnabled = true;
        #nullable disable
        public static IModHelper Helper;
        public static IMonitor Monitor;
        #nullable enable

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;
        }

        public static void LogEvent(IDebugString message)
        {
            Debug.LogEvent(message.ToDebugString());
        }

        public static void LogEvent(string message)
        {
            if (!EventLoggingEnabled)
            {
                return;
            }

            Monitor.Log(message, LogLevel.Debug);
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
                        Debug.LogEvent($"PLAYER GOT EVENT: {player.displayName}");
                        this.transaction.OnAdding(Helper, player);

                        Monitor.Log($"{player.Name} made a transaction!", LogLevel.Info);
                        Monitor.Log($"{this.transaction.Time.ToFullString()}", LogLevel.Info);
                        foreach (string str in this.transaction.GetNotes())
                            Monitor.Log(str, LogLevel.Info);

                        TransactionUtils.AddTransaction(player, this.transaction);
                    }
                    else
                    {
                        Debug.LogEvent($"Decaying data died without creating a transaction!");
                    }

                    return true;
                }

                return false;
            }
        }

        private DecayingData? genericData;
        private Farmer? genericOwner;

        private readonly Dictionary<Farmer, DecayingData> data = new();
        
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
            new FarmerMaxItemsChangedTracker(Helper, Monitor).Fired += OnFarmerMaxItemsChanged;
            new MailReceivedTracker(Helper, Monitor).Fired += OnMailReceived;
            new MailForTomorrowChangedTracker(Helper, Monitor).Fired += OnMailForTomorrowChanged;
            new StatsChangedTracker(Helper, Monitor).Fired += OnStatsChanged;
            new TemporarySpritesItemTracker(Helper, Monitor, new string[] { "BeachNightMarket" }, new string[] { "(O)688" }).Fired += OnTemporarySpritesItem;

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

        void GameLoop_UpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            TickHandle((obj) =>
            {
                obj.ticksLeft -= 1;
            });
        }

        void GameLoop_Saving(object? sender, SavingEventArgs e)
        {
            TickHandle((obj) =>
            {
                obj.ticksLeft = 0;
            });
        }

        void GameLoop_ReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
        {
            genericData = null;
            genericOwner = null;
            data.Clear();
        }

        private void OnStatsChanged(object? sender, StatsChangedEventArgs e)
        {
            if (e.Stat != StatKeys.TotalMoneyGifted)
            {
                return;
            }

            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.TotalMoneyGifted = new TotalMoneyGiftedInfo(
                    oldValue: e.OldValue,
                    newValue: e.NewValue
                );

                value.Regen();
            });
        }

        private void OnMailForTomorrowChanged(object? sender, MailForTomorrowChangedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.MailForTomorrow.Add(e.Mail);

                value.Regen();
            });
        }

        private void OnMailReceived(object? sender, MailReceivedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.MailSeen.Add(e.Mail);

                value.Regen();
            });
        }

        private void OnFarmerMaxItemsChanged(object? sender, FarmerMaxItemsChangedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.MaxItems = new MaxItemsInfo(e.OldMaxItems, e.NewMaxItems);

                value.Regen();
            });
        }

        private void OnQuestClaimed(object? sender, QuestClaimedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.ClaimedQuests
                    .Add(new QuestInfo(e.Quest));

                value.Regen();
            });
        }

        private void OnStockChanged(object? sender, ShopStockChangedEventArgs e)
        {
            Debug.LogEvent(e);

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
            });
        }

        private void OnDaysUntilHouseUpgraded(object? sender, DaysUntilHouseUpgradeChangedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.UpgradedHouses
                    .Add(new HouseUpgradeInfo(e.OldValue, e.NewValue));

                value.Regen();
            });
        }

        private void OnFarmAnimalsChanged(object? sender, FarmAnimalsChangedEventArgs e)
        {
            Debug.LogEvent(e);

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

                value.Regen();
            });
        }

        private void OnBuildingListChanged(object? sender, BuildingListChangedEventArgs e)
        {
            Debug.LogEvent($"Building list changed");

            OnGenericEvent((value) =>
            {
                value.transaction.BoughtBuildings.AddRange(
                e.Added.Select((v) => new BuildingInfo(v)));

                value.transaction.SoldBuildings.AddRange(
                    e.Removed.Select((v) => new BuildingInfo(v)));

                value.Regen();
            });
        }

        private void OnInventoryModified(object? sender, FarmerInventoryChangedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                if (e.QuantityChanged)
                {
                    if (e.OldStack != e.NewStack)
                    {
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.NewItem ?? e.OldItem, e.OldStack, e.NewStack));
                    }
                }
                else
                {
                    if (e.OldItem != null && e.OldItem.Stack != 0)
                    {
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.OldItem, e.OldStack, 0));
                    }
                    if (e.NewItem != null && e.NewItem.Stack != 0)
                    {
                        value.transaction.InventoryInfo.Add(new InventoryItemInfo(e.NewItem, 0, e.NewStack));
                    }
                }

                value.Regen();
            });
        }

        private void OnMoneyChanged(object? sender, MoneyChangedEventArgs e)
        {
            Debug.LogEvent(e);

            void action(DecayingData value)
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

                value.Regen();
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

        private void OnShippingBinItemChanged(object? sender, ShippingBinItemChangedEventArgs e)
        {
            Debug.LogEvent(e);

            void action(DecayingData value)
            {
                value.transaction.SoldShippingBinItems
                    .Add(new ShippingBinItemInfo(e.Item));

                value.Regen();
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

        private void OnToolBeingUpgradedChanged(object? sender, ToolBeingUpgradedChangedEventArgs e)
        {
            Debug.LogEvent(e);

            OnFarmerEvent(e.Player, (value) =>
            {
                value.transaction.UpgradedTools
                    .Add(new ToolUpgradeInfo(e.NewTool));

                value.Regen();
            });
        }

        private void OnTemporarySpritesItem(object? sender, TemporarySpritesItemEventArgs e)
        {
            Debug.LogEvent(e);

            OnGenericEvent((DecayingData data) => {
                data.transaction.DisplayedItems.Add((e.locationId, e.itemId));
            });
        }

        private void OnFarmerEvent(Farmer player, Action<DecayingData> action)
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

            action(data[player]);

        }

        private void OnGenericEvent(Action<DecayingData> action)
        {
            if (genericData == null)
            {
                genericData = CreateDecayingData();
            }

            action(genericData);
        }

        private DecayingData CreateDecayingData()
        {
            return new DecayingData(Helper, 6, 6, new Transaction());
        }
    }
}