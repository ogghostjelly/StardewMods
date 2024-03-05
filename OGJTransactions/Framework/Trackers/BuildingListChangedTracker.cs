using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace OGJTransactions.Framework.Trackers
{
    public class BuildingListChangedTracker : Tracker<BuildingListChangedEventArgs>
    {
        public BuildingListChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.World.BuildingListChanged += (sender, e) => OnFired(e);
        }

    }
}
