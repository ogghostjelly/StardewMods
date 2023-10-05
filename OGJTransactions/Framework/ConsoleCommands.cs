using System;
using StardewValley;
using StardewModdingAPI;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Manager for console commands.
    /// Should only ever be one instance of this.
    /// </summary>
    internal class ConsoleCommands
    {
        protected IModHelper Helper;
        protected IMonitor Monitor;

        public ConsoleCommands(ModEntry mod)
        {
            this.Helper = mod.Helper;
            this.Monitor = mod.Monitor;

            Helper.ConsoleCommands.Add("printtr",
                "Prints a player's transactions. 'printtr <PLAYER_NAME>'",
                PrintTransactions);
        }

        private void PrintTransactions(string command, string[] args)
        {
            Farmer farmer = ParseArgsFarmer(args);
            if (farmer is null)
                return;

            var transactions = farmer.GetTransactions();
            Monitor.Log($"Transactions for {farmer.displayName}", LogLevel.Info);

            if (transactions.Count == 0)
            {
                Monitor.Log($"No transactions.", LogLevel.Info);
                return;
            }

            int i = 0;
            foreach (var value in transactions)
            {
                Monitor.Log($"| {i,-3} |", LogLevel.Info);
                Monitor.Log($"{value.dateTime.ToLocaleString()} {value.dateTime.ToTimeString()}", LogLevel.Info);
                Monitor.Log($"Before: {value.BeforeMoney} After: {value.AfterMoney} Difference: {value.AfterMoney - value.BeforeMoney}", LogLevel.Info);
                if (value.notes.Count > 0)
                    foreach (var note in value.notes)
                    {
                        Monitor.Log(note, LogLevel.Info);
                    }
                i++;
            }
        }

        private Farmer ParseArgsFarmer(string[] args)
        {
            if (!Context.IsWorldReady)
            {
                Monitor.Log($"The world is not ready! Load a save first before you can use this command.", LogLevel.Error);
                return null;
            }

            if (args.Length <= 0)
                return Game1.player;

            if (args.Length >= 2)
            {
                Monitor.Log($"Too many arguments. Expected at most 1 got {args.Length}.", LogLevel.Error);
                return null;
            }

            string searchString = args[0];
            foreach (Farmer farmer in Game1.getOnlineFarmers())
                if (farmer.displayName.StartsWith(searchString, StringComparison.InvariantCultureIgnoreCase))
                    return farmer;

            Monitor.Log($"Can't find a player by that name.", LogLevel.Error);
            return null;
        }
    }
}
