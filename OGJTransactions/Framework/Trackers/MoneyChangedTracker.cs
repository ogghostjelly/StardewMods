using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class MoneyChangedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly int OldMoney;
        public readonly int NewMoney;

        public MoneyChangedEventArgs(Farmer farmer, int oldValue, int newValue)
        {
            this.Player = farmer;
            this.OldMoney = oldValue;
            this.NewMoney = newValue;
        }

        public override string ToDebugString() => $"Farmer '{this.Player?.displayName}' money changed from `{this.OldMoney}` to `{this.NewMoney}`";
    }

    public sealed class MoneyChangedTracker : Tracker<MoneyChangedEventArgs>
    {
        public MoneyChangedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
        }

        void GameLoop_SaveLoaded(object sender, StardewModdingAPI.Events.SaveLoadedEventArgs e)
        {
            Game1.player.teamRoot.Value.money.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFired(new MoneyChangedEventArgs(
                    farmer: null,
                    oldValue: oldValue,
                    newValue: newValue
                ));
            };

            foreach (KeyValuePair<long, Netcode.NetIntDelta> kvp in Game1.player.teamRoot.Value.individualMoney.Pairs)
            {
                IndividualMoney_OnValueAdded(kvp.Key, kvp.Value);
            }

            Game1.player.teamRoot.Value.individualMoney.OnValueAdded += IndividualMoney_OnValueAdded;
        }

        void IndividualMoney_OnValueAdded(long key, Netcode.NetIntDelta value)
        {
            value.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFired(new MoneyChangedEventArgs(
                    farmer: Game1.getFarmerMaybeOffline(key),
                    oldValue: oldValue,
                    newValue: newValue
                ));
            };
        }

    }
}
