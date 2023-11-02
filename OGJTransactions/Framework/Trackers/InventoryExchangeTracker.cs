using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Same as MoneyChangedTracker but includes data about the inventory at the time of the transaction if possible.
    /// Fires multiple times if using shared money.
    /// </summary>
    public class InventoryExchangeTracker : Tracker<InventoryExchangeEventArgs>
    {
        private readonly Dictionary<Farmer, Data<MoneyChangedEventArgs>> lastMoney = new Dictionary<Farmer, Data<MoneyChangedEventArgs>>();
        private readonly Dictionary<Farmer, Data<List<InventoryModifiedEventArgs>>> lastInventory = new Dictionary<Farmer, Data<List<InventoryModifiedEventArgs>>>();

        public InventoryExchangeTracker(
            IModHelper Helper, IMonitor Monitor,
            MoneyChangedTracker moneyChangedTracker,
            InventoryModifiedTracker inventoryModifiedTracker)
            : base(Helper, Monitor)
        {
            moneyChangedTracker.Fired += OnMoneyChanged;
            inventoryModifiedTracker.Fired += OnInventoryModified;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            lastMoney[args.Player] = new Data<MoneyChangedEventArgs>(Game1.ticks, args);
        }

        private void OnInventoryModified(object sender, InventoryModifiedEventArgs args)
        {
            // If data doesn't exist or is outdated then add new data.
            if (!lastInventory.ContainsKey(args.Player) || lastInventory[args.Player].ticks != Game1.ticks)
            {
                lastInventory[args.Player] = new Data<List<InventoryModifiedEventArgs>>(Game1.ticks, new List<InventoryModifiedEventArgs>());
            }
            
            lastInventory[args.Player].data.Add(args);
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!lastMoney.ContainsKey(farmer))
                    continue;

                IEnumerable<InventoryModifiedEventArgs> InventoryModifications = null;
                if (lastInventory.ContainsKey(farmer))
                {
                    if (lastMoney[farmer].ticks == lastInventory[farmer].ticks)
                        InventoryModifications = lastInventory[farmer].data;
                    // For some reason whenever you buy a building from robin
                    // the money ticks are slighly offset, so we are also checking that
                    if (lastMoney[farmer].ticks - 1 == lastInventory[farmer].ticks)
                        InventoryModifications = lastInventory[farmer].data;
                }

                OnFired(new InventoryExchangeEventArgs(
                    Player: farmer,
                    AfterMoney: lastMoney[farmer].data.AfterMoney,
                    BeforeMoney: lastMoney[farmer].data.BeforeMoney,
                    InventoryModifications: InventoryModifications));

                lastMoney.Remove(farmer);
                lastInventory.Remove(farmer);
            }
        }
    }
}
