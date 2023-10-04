using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Tracker.
    /// </summary>
    public abstract class Tracker<TEventArgs>
    {
        /// <summary>
        /// Occurs when the tracker is fired.
        /// </summary>
        public event EventHandler<TEventArgs> Fired;
        /// <summary>
        /// The helper.
        /// </summary>
        protected IModHelper Helper;
        /// <summary>
        /// The monitor.
        /// </summary>
        protected IMonitor Monitor;

        /// <summary>
        /// Fires the tracker.
        /// </summary>
        /// <param name="e">E.</param>
        protected void OnFired(TEventArgs e)
        {
            Fired?.Invoke(this, e);
        }

        protected Tracker(IModHelper Helper, IMonitor Monitor)
        {
            this.Helper = Helper;
            this.Monitor = Monitor;
        }
    }
}
