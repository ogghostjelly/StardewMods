using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detect when a <c>Farmer</c>'s money changes.
    /// Fires for every player if using shared money.
    /// </summary>
    public class MoneyChangedTracker : Tracker<MoneyChangedEventArgs>
    {
        private readonly Dictionary<Farmer, int> lastMoney = new Dictionary<Farmer, int>();

        public MoneyChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!lastMoney.ContainsKey(farmer))
                    lastMoney.Add(farmer, farmer.Money);

                if (farmer.Money - lastMoney[farmer] == 0)
                    continue;

                OnFired(new MoneyChangedEventArgs(
                    Player: farmer,
                    AfterMoney: farmer.Money,
                    BeforeMoney: lastMoney[farmer]));

                lastMoney[farmer] = farmer.Money;
            }
        }
    }
}
