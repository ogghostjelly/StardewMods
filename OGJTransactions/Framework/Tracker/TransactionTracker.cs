using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using System.Collections.Generic;
using StardewValley;
using System;
using OGJTransactions.Framework.Models;
using StardewModdingAPI.Events;

namespace OGJTransactions.Framework.Tracker
{
    public class TransactionEventArgs : EventArgs
    {
        public readonly Farmer Farmer;
        public readonly Transaction Transaction;

        public TransactionEventArgs(Farmer farmer, Transaction transaction)
        {
            this.Farmer = farmer;
            this.Transaction = transaction;
        }
    }

    public sealed class TransactionTracker : Tracker<TransactionEventArgs>
    {
        // How does the transaction tracker works?
        // 
        // Any event happening (A building spawned, money changed, inventory changed etc.) will create some decaying data
        // decaying data will die after a few ticks
        // while the data is alive, any subsequent events will get appended to the decaying data
        // 
        // when the decaying data dies, we will check if all the events appended to it, make it a valid transaction
        // e.g (money changed + building spawned) must mean the player bought a building
        // but (inventory changed + animal spawned) isn't a proper transaction
        // 
        // there are two types of events: generic and farmer
        // generic events happen to everyone, farmer events happen to a specific player
        // e.g (building spawned) is a generic event but (money changed) is a farmer event
        // this makes it hard to know who bought the building since it isn't tied to a specific player
        //
        // TODO explain genericData vs farmerData

        public class DecayingData<T>
        {
            public readonly uint MaxTicksLeft;
            public readonly uint RegenAmount;
            public T Value;
            private uint ticksLeft;

            public DecayingData(uint maxTicksLeft, uint regenAmount)
            {
                this.MaxTicksLeft = maxTicksLeft;
                this.RegenAmount = regenAmount;
                this.ticksLeft = maxTicksLeft;
            }

            public bool IsDead() => this.ticksLeft <= 0;
            public void Regen() => this.ticksLeft = Math.Min(this.MaxTicksLeft, this.ticksLeft + this.RegenAmount);

            public void Tick()
            {
                this.ticksLeft = Math.Max(this.ticksLeft - 1, 0);
            }
        }

        public class Data : DecayingData<Transaction>
        {
            public Data(Transaction value, uint maxTicksLeft, uint regenAmount) : base(maxTicksLeft, regenAmount)
            {
                this.Value = value;
            }

            public Data() : this(new Transaction(), 6, 6)
            {
            }

            public bool IsValid()
            {
                return this.Value.OldMoney != this.Value.NewMoney;
            }
        }

        private (Farmer farmer, Data data) genericData;
        private readonly Dictionary<Farmer, Data> farmerData
            = new Dictionary<Farmer, Data>();

        public TransactionTracker(
            IModHelper helper,
            IMonitor monitor,
            MoneyChangedTracker moneyChanged, 
            UseSeparateWalletsChangedTracker useSeparateWalletsChanged,
            FarmerInventoryChangedTracker farmerInventoryChanged
        ) : base(helper, monitor) {
            this.Helper = helper;
            this.Monitor = monitor;

            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;

            moneyChanged.Fired += MoneyChanged_Fired;
            useSeparateWalletsChanged.Fired += UseSeparateWalletsChanged_Fired;
            farmerInventoryChanged.Fired += FarmerInventoryChanged_Fired;
        }

        void OnDataDied(Farmer farmer, Data data)
        {
            if (!data.IsValid())
            {
                return;
            }

            if (farmer != null)
            {
                data.Value.LocationId = farmer.currentLocation.NameOrUniqueName;
            }

            OnFired(new TransactionEventArgs(farmer: farmer, transaction: data.Value));
        }

        void GameLoop_UpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
            {
                return;
            }

            // Tick farmerData
            foreach (Farmer farmer in farmerData.Keys)
            {
                Data data = farmerData[farmer];

                if (farmer != this.genericData.farmer)
                {
                    data.Tick();

                    if (data.IsDead())
                    {
                        OnDataDied(farmer, data);
                        farmerData.Remove(farmer);
                    }
                }
            }

            // Tick genericData
            if (genericData.data != null)
            {
                genericData.data.Tick();

                if (genericData.data.IsDead())
                {
                    OnDataDied(genericData.farmer, genericData.data);
                    farmerData.Remove(genericData.farmer);
                    genericData = (null, null);
                }
            }
        }

        void MoneyChanged_Fired(object sender, MoneyChangedEventArgs e)
        {
            void action(Data x)
            {
                if (x.Value.NewMoney != x.Value.OldMoney)
                {
                    x.Value.OldMoney = Math.Min(e.OldMoney, x.Value.OldMoney);
                    x.Value.NewMoney = Math.Max(e.NewMoney, x.Value.NewMoney);
                }
                else
                {
                    x.Value.OldMoney = e.OldMoney;
                    x.Value.NewMoney = e.NewMoney;
                }

                x.Regen();
            }

            if (e.Farmer != null)
            {
                OnFarmerEvent(e.Farmer, action);
            }
            else
            {
                OnGenericEvent(action);
            }
        }

        void UseSeparateWalletsChanged_Fired(object sender, UseSeparateWalletsChangedEventArgs e)
        {
            OnGenericEvent(x =>
            {
                x.Value.Funds = e.NewValue ? FundsType.Split : FundsType.Merge;
                x.Regen();
            });
        }

        void FarmerInventoryChanged_Fired(object sender, FarmerInventoryChangedEventArgs e)
        {
            OnFarmerEvent(e.Farmer, x =>
            {
                x.Value.FarmerInventoryChanges.Apply(e);
            });
        }

        private void OnFarmerEvent(Farmer farmer, Action<Data> func)
        {
            // If farmer shouldn't be tracked, then ignore
            if (!TrackerUtils.ShouldTrack(Helper, farmer))
            {
                return;
            }

            // If farmerData doesn't already exist
            if (!farmerData.ContainsKey(farmer))
            {
                // Add farmer to genericData if available
                if (genericData.farmer == null)
                {
                    if (this.genericData.data == null)
                    {
                        this.genericData.data = new Data();
                    }

                    farmerData.Add(farmer, genericData.data);
                    genericData.farmer = farmer;
                }
                else
                {
                    // Add farmer to farmerData
                    farmerData.Add(farmer, new Data());
                }
            }

            // Append data from the event to the farmer data
            func(farmerData[farmer]);
        }

        private void OnGenericEvent(Action<Data> func)
        {
            // Create genericData.data if it doesn't exist
            if (genericData.data == null)
            {
                genericData.data = new Data();
            }

            // Append data from the event to the farmer data
            func(genericData.data);
        }
    }
}
