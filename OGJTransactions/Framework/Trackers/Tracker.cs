using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;


namespace OGJTransactions.Framework.Trackers
{
    // Includes some data and ticks, used a lot in many trackers.
    internal class Data<T>
    {
        public readonly int ticks;
        public readonly T data;

        public Data(int ticks, T data)
        {
            this.ticks = ticks;
            this.data = data;
        }
    }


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
