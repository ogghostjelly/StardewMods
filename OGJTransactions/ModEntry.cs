using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework;
using OGJTransactions.Framework.Events;
using OGJTransactions.Framework.Models;


namespace OGJTransactions
{
    /// <summary>
    /// Key value pair extensions.
    /// </summary>
    internal static class KeyValuePairExtensions
    {
        public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair, out TKey key, out TValue value)
        {
            key = keyValuePair.Key;
            value = keyValuePair.Value;
        }
    }


    /// <summary>
    /// Dictionary that will create an entry in the dictionary if a key is indexed that doesn't exist
    /// </summary>
    internal class SafeIndexedDictionary<TKey, TValue> : Dictionary<TKey, TValue>
    {
        private readonly Func<TKey, TValue> _createDefault;

        public SafeIndexedDictionary(Func<TKey, TValue> createDefault)
        {
            this._createDefault = createDefault;
        }

        public new TValue this[TKey key]
        {
            get
            {
                if (!this.ContainsKey(key))
                    this.Add(key, _createDefault(key));

                return base[key];
            }
            set
            {
                if (!this.ContainsKey(key))
                    this.Add(key, _createDefault(key));

                base[key] = value;
            }
        }
    }


    // need select farmer menu
    internal sealed class ModEntry : Mod
    {
        public static ModEntry instance;
        private readonly Dictionary<Farmer, TransactionTracker> trackers = new Dictionary<Farmer, TransactionTracker>();
        public Farmer MasterTracker = null;

        public override void Entry(IModHelper helper)
        {
            instance = this;

            ConsoleCommands.Initialize(this);
            OGJTracker.Initialize(Helper, Monitor);

            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnSaveLoaded(object sender, SaveLoadedEventArgs args)
        {
            foreach (Farmer farmer in Game1.getAllFarmers())
            {
                this.trackers[farmer] = new TransactionTracker(farmer, this)
                {
                    canTrack = () => ShouldTrack(farmer)
                };
            }
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            Farmer tmpMasterTracker = null;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!HasOGJTransactions(farmer))
                    continue;

                if (tmpMasterTracker == null)
                    tmpMasterTracker = farmer;

                if (farmer.UniqueMultiplayerID > tmpMasterTracker.UniqueMultiplayerID)
                    tmpMasterTracker = farmer;
            }

            MasterTracker = tmpMasterTracker;
        }

        public bool ShouldTrack(Farmer player)
        {
            if (!Context.IsWorldReady)
                return false;

            if (player.IsLocalPlayer)
                return true;
            
            if (HasOGJTransactions(player))
                return false;
            
            return MasterTracker == Game1.player;
        }

        private bool HasOGJTransactions(Farmer farmer)
        {
            if (farmer.IsLocalPlayer)
                return true;

            IMultiplayerPeer peer = Helper.Multiplayer.GetConnectedPlayer(farmer.UniqueMultiplayerID);
            return peer.HasSmapi && (peer.GetMod(Helper.ModContent.ModID) != null);
        }
    }
}

/*
not seperated wallets tracker

Utility.ForAllLocations((GameLocation location) =>
{
    foreach (NPC value in location.getCharacters())
    {
        value.addedSpeed = 10;
    }
});

new Buff(0, 0, 0, 0, 0, 0, 0, 0, 0, speed: 0, 0, 0, minutesDuration: 1, source: "OGJ Fast NPCs", displaySource: "");

/// <summary>The unique buff ID for the player speed.</summary>
private readonly int BuffUniqueID = 58012398;

// add or update buff
int buffId = this.BuffUniqueID + context.Config.MoveSpeed;
Buff? buff = Game1.buffsDisplay.otherBuffs.FirstOrDefault(p => p.which == buffId);
if (buff == null)
{
    Game1.buffsDisplay.addOtherBuff(
        buff = new Buff(0, 0, 0, 0, 0, 0, 0, 0, 0, speed: context.Config.MoveSpeed, 0, 0, minutesDuration: 1, source: "CJB Cheats Menu", displaySource: I18n.ModName()) { which = buffId }
    );
}
buff.millisecondsDuration = 50;
*/
