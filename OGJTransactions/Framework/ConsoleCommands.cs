using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OGJTransactions.Framework.Models;
using OGJTransactions.Framework.Test;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework
{
    internal static class ConsoleCommands
    {
        #nullable disable
        private static IModHelper Helper;
        private static IMonitor Monitor;
        #nullable enable

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;

            Helper.ConsoleCommands.Add("tr", "Prints transactions of a player to console. usage: `tr <PLAYER_NAME>`", PrintTransactions);
            Helper.ConsoleCommands.Add("vtr", "Opens a GUI to view the transactions of a player. usage: `vtr <PLAYER_NAME>`", ViewTransactions);
            Helper.ConsoleCommands.Add("erasealltransactions", "!! Erases ALL transactions !!", EraseAllTransactions);
        }


        private enum Error
        {
            OK,
            WorldNotReady,
            PlayerNotFound,
        }
        
        private static readonly string[] ErrorMessage = {
            "",
            "The world isn't ready yet! Please load a save first before using this command.",
            "Couldn't find a player by that name!",
        };


        private static void EraseAllTransactions(string name, string[] args)
        {
            if (!Context.IsWorldReady)
            {
                Monitor.Log(ErrorMessage[(int) Error.WorldNotReady], LogLevel.Error);
                return;
            }

            if (args.Length == 0)
            {
                Monitor.Log("To ensure people dont accidentally run this command you need to provide your username. Try 'erasealltransactions <NAME>'", LogLevel.Error);
                return;
            }

            string input = args.Aggregate(new StringBuilder(), (builder, value)
                => builder.Append(' ').Append(value)
                ).ToString().Trim();

            if (input != Game1.player.Name)
            {
                Monitor.Log("That isn't your name! Try 'erasealltransactions <NAME>'", LogLevel.Error);
                return;
            }

            foreach (var player in Game1.getAllFarmers())
            {
                TransactionUtils.SetTransactions(player, new List<Transaction>());
            }

            Monitor.Log("Successfully erased all transactions.", LogLevel.Info);
        }
        
        private static void ViewTransactions(string name, string[] args)
        {
            var error = ParseFarmer(args, out Farmer? player);
            if (player == null)
            {
                Monitor.Log(ErrorMessage[(int)error], LogLevel.Error);
                return;
            }

            if (Game1.activeClickableMenu != null)
            {
                Monitor.Log("You are already inside a menu! Please leave the menu before opening another one.", LogLevel.Error);
                return;
            }

            Monitor.Log($"Showing transactions for {player.Name}.", LogLevel.Info);

            Game1.activeClickableMenu = new TransactionLog(player);
        }

        private static void PrintTransactions(string name, string[] args)
        {
            var error = ParseFarmer(args, out Farmer? player);
            if (player == null)
            {
                Monitor.Log(ErrorMessage[(int)error], LogLevel.Error);
                return;
            }

            var data = TransactionUtils.GetTransactions(player);

            if (data.Count <= 0) {
                Monitor.Log("No transactions.");
            }

            foreach (var value in data)
            {
                Monitor.Log($"| {player.Name, -27} |", LogLevel.Info);
                Monitor.Log($"{value.Time.ToFullString()}", LogLevel.Info);
                foreach (string str in value.GetNotes())
                    Monitor.Log(str, LogLevel.Info);
            }
        }

        private static Error ParseFarmer(string[] args, out Farmer? farmer)
        {
            if (!Context.IsWorldReady)
            {
                farmer = null;
                return Error.WorldNotReady;
            }

            if (args.Length == 0)
            {
                farmer = Game1.player;
                return Error.OK;
            }

            string input = args.Aggregate(new StringBuilder(), (builder, value)
                => builder.Append(' ').Append(value)
                ).ToString().Trim();

            farmer = FuzzySearchFarmers(input);
            if (farmer == null)
            {
                return Error.PlayerNotFound;
            }

            return Error.OK;
        }


        private static Farmer? FuzzySearchFarmers(string name)
        {
            foreach (Farmer player in Game1.getAllFarmers())
            {
                if (player.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase))
                {
                    return player;
                }
            }

            return null;
        }
    }
}
