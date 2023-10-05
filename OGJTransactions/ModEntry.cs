using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using OGJTransactions.Framework;
using OGJTransactions.Framework.Trackers;
using System;


namespace OGJTransactions
{
    internal sealed class ModEntry : Mod
    {
        internal TransactionTracker transactionTracker;
        internal ConsoleCommands consoleCommands;

        public override void Entry(IModHelper helper)
        {
            OGJTracker.Initialize(Helper, Monitor);
            transactionTracker = new TransactionTracker(this);
            consoleCommands = new ConsoleCommands(this);
        }
    }
}