using System;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;


namespace OGJTransactions.Framework.Trackers
{
    public abstract class TrackerEventArgs : EventArgs, IDebugString
    {
        public abstract string ToDebugString();
    }

    /// <summary>
    /// Base class for all trackers.
    /// </summary>
    public abstract class Tracker<TEventArgs>
    {
        /// <summary>
        /// Occurs when the tracker is fired.
        /// </summary>
        public event EventHandler<TEventArgs>? Fired;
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
        /// <param name="args">Event args.</param>
        protected void OnFired(TEventArgs args)
        {
            // Causes problems if the error propogates into sdv source code
            // so we catch it here and print it
            try
            {
                Fired?.Invoke(this, args);
            }
            catch (Exception e)
            {
                Monitor.Log(e.ToString(), LogLevel.Error);
            }
        }

        protected Tracker(IModHelper Helper, IMonitor Monitor)
        {
            this.Helper = Helper;
            this.Monitor = Monitor;
        }
    }
}
