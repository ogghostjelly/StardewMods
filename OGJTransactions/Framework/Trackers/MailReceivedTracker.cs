using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class MailReceivedEventArgs : EventArgs
    {
        public readonly Farmer Player;
        public readonly string Mail;

        public MailReceivedEventArgs(Farmer farmer, string mail)
        {
            this.Player = farmer;
            this.Mail = mail;
        }
    }

    public sealed class MailReceivedTracker : Tracker<MailReceivedEventArgs>
    {
        public MailReceivedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                farmer.mailReceived.OnValueAdded += (value) =>
                {
                    OnFired(new MailReceivedEventArgs(
                        farmer: farmer,
                        mail: value
                    ));
                };
            });
        }
    }
}
