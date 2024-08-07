using System;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Tracker
{
    public class UseSeparateWalletsChangedEventArgs : EventArgs
    {
        public readonly bool OldValue;
        public readonly bool NewValue;

        public UseSeparateWalletsChangedEventArgs(bool oldValue, bool newValue)
        {
            this.OldValue = oldValue;
            this.NewValue = newValue;
        }
    }

    public sealed class UseSeparateWalletsChangedTracker : Tracker<UseSeparateWalletsChangedEventArgs>
    {
        public UseSeparateWalletsChangedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            Helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
        }

        void GameLoop_SaveLoaded(object sender, StardewModdingAPI.Events.SaveLoadedEventArgs e)
        {
            Game1.player.teamRoot.Value.useSeparateWallets.fieldChangeEvent += (field, oldValue, newValue) =>
            {
                OnFired(new UseSeparateWalletsChangedEventArgs(oldValue: oldValue, newValue: newValue));
            };
        }
    }
}
