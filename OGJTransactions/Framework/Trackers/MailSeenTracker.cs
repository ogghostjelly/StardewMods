using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class MailSeenEventArgs : EventArgs
    {
        public readonly Farmer Player;
        public readonly string Mail;

        public MailSeenEventArgs(Farmer farmer, string mail)
        {
            this.Player = farmer;
            this.Mail = mail;
        }
    }

    /// <summary>
    /// Tracks when a <c>Farmer</c> has seen a piece of mail.
    /// </summary>
    public sealed class MailSeenTracker : Tracker<MailSeenEventArgs>
    {
        public MailSeenTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                // mailReceived stores all mail the farmer has received/seen
                // so we check when a value is added
                farmer.mailReceived.OnValueAdded += (value) =>
                {
                    OnFired(new MailSeenEventArgs(
                        farmer: farmer,
                        mail: value
                    ));
                };
            });
        }
    }
}
