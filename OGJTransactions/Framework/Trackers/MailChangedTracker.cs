using System;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class MailForTomorrowChangedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly string Mail;
        public readonly bool Added;

        public MailForTomorrowChangedEventArgs(Farmer farmer, string mail, bool added)
        {
            this.Player = farmer;
            this.Mail = mail;
            this.Added = added;
        }

        public override string ToDebugString() => $"Farmer '{this.Player?.displayName}` received mail queued for tomorrow `{this.Mail}`";
    }
    
    public sealed class MailForTomorrowChangedTracker : Tracker<MailForTomorrowChangedEventArgs>
    {
        public MailForTomorrowChangedTracker(IModHelper Helper, IMonitor Monitor) : base(Helper, Monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                farmer.mailForTomorrow.OnValueAdded += (value) => OnFired(new MailForTomorrowChangedEventArgs(
                    farmer: farmer,
                    mail: value,
                    added: true
                ));

                farmer.mailForTomorrow.OnValueRemoved += (value) => OnFired(new MailForTomorrowChangedEventArgs(
                    farmer: farmer,
                    mail: value,
                    added: false
                ));
            });
        }
    }

    public class MailReceivedEventArgs : TrackerEventArgs
    {
        public readonly Farmer Player;
        public readonly string Mail;

        public MailReceivedEventArgs(Farmer farmer, string mail)
        {
            this.Player = farmer;
            this.Mail = mail;
        }

        public override string ToDebugString() => $"Farmer '{this.Player?.displayName}` received mail `{this.Mail}`";
    }

    /// <summary>
    /// Tracks when a <c>Farmer</c> has seen (aka received) a piece of mail.
    /// </summary>
    public sealed class MailReceivedTracker : Tracker<MailReceivedEventArgs>
    {
        public MailReceivedTracker(IModHelper helper, IMonitor monitor) : base(helper, monitor)
        {
            FarmerInitializer.Connect((farmer) =>
            {
                // mailReceived stores all mail the farmer has received/seen
                // so we check when a value is added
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
