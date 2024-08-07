using System.Text;
using OGJTransactions.Framework.Tracker;
using OGJTransactions.Framework.Utils;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions
{
    // TODO
    // No designated master tracker so possible conflicts
    // 
    // Serializing/Deserializing references just duplicates it, why must you make me suffer.
    // store pointers and use properties/functions to get the object type
    // e.g (string locationId) (string Location => Game1.getLocation(this.locationId))

    public static class Main
    {
        public static Mod mod;
    }

    internal sealed class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            Main.mod = this;

            var moneyChanged = new MoneyChangedTracker(Helper, Monitor);
            var useSeparateWalletsChanged = new UseSeparateWalletsChangedTracker(Helper, Monitor);
            var farmerInventoryChanged = new FarmerInventoryChangedTracker(Helper, Monitor);

            moneyChanged.Fired += (sender, e) => Debug("MoneyChanged", e.Farmer, null, e.OldMoney, e.NewMoney);
            useSeparateWalletsChanged.Fired += (sender, e) => Debug("UseSeparateWalletsChanged", null, null, e.OldValue, e.NewValue);
            farmerInventoryChanged.Fired += (sender, e) => Debug("FarmerInventoryChanged." + (e.QuantityChanged ? "QuantityChanged" : "SlotChanged"), e.Farmer, e.Index, e.OldStack, e.NewStack);

            var transactionTracker = new TransactionTracker(
                helper: Helper,
                monitor: Monitor,
                moneyChanged: moneyChanged,
                useSeparateWalletsChanged: useSeparateWalletsChanged,
                farmerInventoryChanged: farmerInventoryChanged
            );

            transactionTracker.Fired += TransactionTracker_Fired;
        }

        void TransactionTracker_Fired(object sender, TransactionEventArgs e)
        {
            Monitor.Log($"[--------------------]");
            Monitor.Log($"Data died for {e.Farmer?.displayName ?? "null"} at {Game1.ticks}");
            Monitor.Log($"from {e.Transaction.OldMoney} to {e.Transaction.NewMoney}");
            Monitor.Log($"InventoryChanges: {e.Transaction.FarmerInventoryChanges.ToDebugString()}");
            Monitor.Log($"[--------------------]");

            e.Farmer.AddTransaction(e.Transaction);

            Monitor.Log($"{e.Farmer.GetTransactions().ToDebugString()}");
        }

        private void Debug(string title, object p_for, object at, object from, object to)
        {
            Monitor.Log(Debug(title, p_for?.ToDebugString(), at?.ToDebugString(), from?.ToDebugString(), to?.ToDebugString()));
        }

        private string Debug(string title, string p_for, string at, string from, string to)
        {
            var ret = new StringBuilder();

            ret.Append($"{title} > ");

            if (p_for != null)
            {
                ret.Append($"for {p_for} ");
            }
            if (at != null)
            {
                ret.Append($"at {at} ");
            }
            if (from != null)
            {
                ret.Append($"from {from} ");
            }
            if (to != null)
            {
                ret.Append($"to {to} ");
            }

            return ret.ToString();
        }
    }
}