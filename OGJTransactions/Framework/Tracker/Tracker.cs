using System;
using StardewModdingAPI;
namespace OGJTransactions.Framework.Tracker
{
    public abstract class Tracker<T>
    {
        public event EventHandler<T> Fired;

        protected IModHelper Helper;
        protected IMonitor Monitor;

        protected Tracker(IModHelper helper, IMonitor monitor)
        {
            this.Helper = helper;
            this.Monitor = monitor;
        }

        protected void OnFired(T args)
        {
            try
            {
                this.Fired?.Invoke(this, args);
            }
            catch (Exception e)
            {
                this.Monitor?.Log(e?.ToString(), LogLevel.Error);
            }
        }
    }
}
