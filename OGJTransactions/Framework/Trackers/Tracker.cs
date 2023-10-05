using System;
using StardewModdingAPI;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Base class for all trackers.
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
