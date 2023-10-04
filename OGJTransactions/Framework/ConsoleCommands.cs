using System;
using System.Diagnostics.Contracts;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;
using OGJTransactions.Framework.Models;


namespace OGJTransactions.Framework
{
    public static class ConsoleCommands
    {
        internal abstract class Command
        {
            public string Name;
            public string Documentation;

            public abstract void Call(string command, string[] args);

            protected Command(string Name, string Documentation)
            {
                this.Name = Name;
                this.Documentation = Documentation;
            }

            internal void Add(ICommandHelper commandHelper)
            {
                commandHelper.Add(this.Name, this.Documentation, this.Call);
            }
        }

        internal class PlayerCommand : Command
        {
            private readonly Action<Farmer> Command;

            public PlayerCommand(string Name, string Documentation, Action<Farmer> Command) : base(Name, Documentation)
            {
                Contract.Requires(Command != null);
                this.Command = Command;
            }

            public override void Call(string command, string[] args)
            {
                Farmer Player = ParseArgs(args);
                if (Player != null)
                    Command?.Invoke(Player);
            }

            private static Farmer ParseArgs(string[] args)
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

        internal class EmptyCommand : Command
        {
            private readonly Action Command;

            public EmptyCommand(string Name, string Documentation, Action Command) : base(Name, Documentation)
            {
                Contract.Requires(Command != null);
                this.Command = Command;
            }

            public override void Call(string command, string[] args)
            {
                Command();
            }
        }


        private static IModHelper Helper;
        private static IMonitor Monitor;
        private static ModEntry ModInstance;

        private static readonly Command[] commands =
        {
            new PlayerCommand(
                "printtr",
                "Prints a player's transaction history",
                PrintTransactions),
            new PlayerCommand(
                "erasetr",
                "Erase a player's transaction history 'erasetr <PlayerName>'. ONLY USE IF YOU KNOW WHAT YOU'RE DOING!",
                EraseTransactions),
            new EmptyCommand(
                "printtrackerinfo",
                "Prints some debug info about the trackers",
                IsTrackingTransactions)
        };
        
        internal static void Initialize(ModEntry mod)
        {
            ModInstance = mod;
            Helper = mod.Helper;
            Monitor = mod.Monitor;

            foreach (Command command in commands)
            {
                command.Add(Helper.ConsoleCommands);
            }
        }

        private static void PrintTransactions(Farmer farmer)
        {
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

        private static void EraseTransactions(Farmer farmer)
        {
            farmer.ClearTransactions();
            Monitor.Log($"Erased transactions for {farmer}", LogLevel.Info);
        }

        private static void IsTrackingTransactions()
        {
            Monitor.Log($"MasterTracker: {ModInstance.MasterTracker.displayName}", LogLevel.Info);

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                Monitor.Log($"Is tracking {farmer.displayName}: {ModInstance.ShouldTrack(farmer)}", LogLevel.Info);
            }
        }
    }
}
