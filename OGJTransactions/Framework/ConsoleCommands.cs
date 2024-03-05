using System;
using Newtonsoft.Json;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework
{
    internal static class ConsoleCommands
    {
        private static IModHelper Helper;
        private static IMonitor Monitor;

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;

            Helper.ConsoleCommands.Add("printtr", "Prints transactions", PrintTransactions);
        }

        private static void PrintTransactions(string name, string[] args)
        {
            Farmer player;

            if (args.Length == 0)
            {
                player = Game1.player;
            }
            else
            {
                player = FuzzySearchOnlineFarmers(args[0]);

                if (player == null)
                {
                    Monitor.Log("Couldn't find a player by that name!", LogLevel.Error);
                    return;
                }
            }

            var data = TransactionUtils.GetTransactions(player);

            foreach (var value in data)
            {
                Monitor.Log($"| {player.Name, -27} |", LogLevel.Info);
                foreach (string str in value.RepresentAsString())
                    Monitor.Log(str, LogLevel.Info);
            }
        }

        private static Farmer FuzzySearchOnlineFarmers(string name)
        {
            foreach (Farmer player in Game1.getOnlineFarmers())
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
