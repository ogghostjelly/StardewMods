using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using OGJTransactions.Framework.Models;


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
                "Prints a player's transactions. 'printtr' or 'printtr <PLAYER_NAME>'",
                PrintTransactions);
            Helper.ConsoleCommands.Add("erasetr",
                "Erases a player's transactions. 'printtr <PLAYER_NAME>'",
                EraseTransactions);
            Helper.ConsoleCommands.Add("writetr",
                "Writes transaction data to a json file in the mod folder. 'writetr' or 'writetr <PLAYER_NAME>'",
                WriteTransactions);
            Helper.ConsoleCommands.Add("loadtr",
                "Loads transaction data from a json file in the mod folder. 'loadtr <PLAYER_NAME>'",
                LoadTransactions);
            Helper.ConsoleCommands.Add("istr",
                "Prints if this client is tracking that player. 'istr <PLAYER_NAME>'",
                IsTracking);
        }

        private void IsTracking(string command, string[] args)
        {
            if (!ParseArgsFarmer(args, out Farmer farmer))
                return;

            Monitor.Log($"Is tracking '{farmer.displayName}': {Helper.ShouldTrack(farmer)}", LogLevel.Info);
        }

        private void PrintTransactions(string command, string[] args)
        {
            if (!ParseArgsFarmer(args, out Farmer farmer))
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

        private void EraseTransactions(string command, string[] args)
        {
            if (!ParseArgsFarmer(args, out Farmer farmer, true))
                return;

            farmer.SetTransactions(new List<Transaction>());
            Monitor.Log($"Erased transactions for {farmer.displayName}", LogLevel.Info);
        }

        private void WriteTransactions(string command, string[] args)
        {
            void Write(Farmer f)
            {
                this.Helper.Data.WriteJsonFile($"{Constants.SaveFolderName}/{f.UniqueMultiplayerID}_{f.displayName}", f.GetTransactions());
            }

            if (!ParseArgsFarmer(args, out Farmer farmer))
                return;

            if (farmer is null)
            {
                foreach (Farmer f in Game1.getAllFarmers())
                {
                    Monitor.Log($"Writing transactions for {f.displayName}.");
                    Write(f);
                }
            }
            else
            {
                Monitor.Log($"Writing transactions for {farmer.displayName}.");
                Write(farmer);
            }
        }

        private void LoadTransactions(string command, string[] args)
        {
            if (!ParseArgsFarmer(args, out Farmer farmer, true))
                return;

            Monitor.Log($"Loaded transactions for {farmer.displayName}.");
            farmer.SetTransactions(this.Helper.Data.ReadJsonFile<List<Transaction>>($"{Constants.SaveFolderName}/{farmer.UniqueMultiplayerID}_{farmer.displayName}"));
        }

        private bool ParseArgsFarmer(string[] args, out Farmer farmer, bool expectFirstArg = false)
        {
            farmer = null;

            if (!Context.IsWorldReady)
            {
                Monitor.Log($"The world is not ready! Load a save first before you can use this command.", LogLevel.Error);
                return false;
            }

            if (args.Length <= 0)
            {
                if (expectFirstArg)
                {
                    Monitor.Log($"The world is not ready! Load a save first before you can use this command.", LogLevel.Error);
                    return false;
                }
                farmer = Game1.player;
                return true;
            }

            if (args.Length >= 2)
            {
                Monitor.Log($"Too many arguments. Expected at most 1 got {args.Length}.", LogLevel.Error);
                return false;
            }

            string searchString = args[0];
            foreach (Farmer f in Game1.getOnlineFarmers())
            {
                if (f.displayName.StartsWith(searchString, StringComparison.InvariantCultureIgnoreCase))
                {
                    farmer = f;
                    return true;
                }
            }

            Monitor.Log($"Can't find a player by that name.", LogLevel.Error);
            return false;
        }
    }
}
