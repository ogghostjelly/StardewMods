using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI.Events;
using System.Collections.Generic;

namespace OGJTransactions.Framework.Trackers
{
    public class StatsChangedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly string Stat;  
        public readonly uint OldValue;
        public readonly uint NewValue;

        public StatsChangedEventArgs(Farmer player, string stat, uint oldValue, uint newValue)
        {
            this.Player = player;
            this.Stat = stat;
            this.OldValue = oldValue;
            this.NewValue = newValue;
        }

        public override string ToDebugString() => $"Stat '{this.Stat}' changed for '{this.Player?.displayName}' from '{this.OldValue}' to '{this.NewValue}'";
    }

    public class StatsChangedTracker : Tracker<StatsChangedEventArgs>
    {
        private Dictionary<(Farmer, string), uint> lastValues
            = new Dictionary<(Farmer, string), uint>();

        public StatsChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
            Helper.Events.GameLoop.ReturnedToTitle += OnReturnedToTitle;
        }

        private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
        {
            lastValues.Clear();
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                foreach (var kvp in farmer.stats.Values)
                {
                    var key = (farmer, kvp.Key);

                    if (!lastValues.ContainsKey(key))
                    {
                        lastValues.Add(key, kvp.Value);
                        continue;
                    }

                    if (lastValues[key] == kvp.Value)
                    {
                        continue;
                    }

                    OnFired(new StatsChangedEventArgs(
                        player: farmer,
                        stat: kvp.Key,
                        oldValue: lastValues[key],
                        newValue: kvp.Value
                    ));

                    lastValues[key] = kvp.Value;
                }
            }
        }
    }
}
