using System.Collections.Generic;
using Netcode;
using OGJTransactions.Framework.Events;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Tracks when a <see cref="Farmer"/>s money changes.
    /// See also <seealso cref="MoneyChangedEventArgs"/>
    /// </summary>
    public class MoneyChangedTracker : Tracker<MoneyChangedEventArgs>
    {
        // Short explanation on how SDV stores money.
        // SDV Stores the farmers money in 2 places: FarmerTeam.individualMoney and FarmerTeam.money
        // The game will switch between these two storage spaces, depending on wether use separate wallets is on or not
        
        private Dictionary<long, NetFieldBase<int, NetIntDelta>.FieldChange> connections
            = new Dictionary<long, NetFieldBase<int, NetIntDelta>.FieldChange>();

        public MoneyChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
            Helper.Events.GameLoop.ReturnedToTitle += GameLoop_ReturnedToTitle;
        }

        void GameLoop_SaveLoaded(object sender, SaveLoadedEventArgs e)
        {
            Game1.player.team.individualMoney.OnValueAdded += IndividualMoney_OnValueAdded;
            Game1.player.team.individualMoney.OnValueRemoved += IndividualMoney_OnValueRemoved;
            Game1.player.team.money.fieldChangeEvent += Money_FieldChangeEvent;

            foreach (var kvp in Game1.player.team.individualMoney.Pairs)
            {
                IndividualMoney_OnValueAdded(kvp.Key, kvp.Value);
            }
        }

        void GameLoop_ReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
        {
            connections.Clear();
        }


        void IndividualMoney_OnValueAdded(long key, NetIntDelta value)
        {
            connections.Add(key, (field, oldValue, newValue) =>
            {
                OnFired(new MoneyChangedEventArgs(
                    player: Game1.getFarmer(key),
                    oldMoney: oldValue,
                    newMoney: newValue
                ));
            });

            value.fieldChangeEvent += connections[key];
        }

        void IndividualMoney_OnValueRemoved(long key, NetIntDelta value)
        {
            value.fieldChangeEvent -= connections[key];
            connections.Remove(key);
        }

        void Money_FieldChangeEvent(NetIntDelta field, int oldValue, int newValue)
        {
            OnFired(new MoneyChangedEventArgs(
                player: null,
                oldMoney: oldValue,
                newMoney: newValue
            ));
        }

    }
}
