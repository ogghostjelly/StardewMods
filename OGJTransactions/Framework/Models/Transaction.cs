using System;
using System.Collections.Generic;
using OGJTransactions.Framework.Tracker;
using StardewValley;
using System.Xml.Serialization;

namespace OGJTransactions.Framework.Models
{
    [Serializable]
    public class Transaction
    {
        public SDateTime Time;
        public int NewMoney;
        public int OldMoney;
        public FundsType? Funds;
        public ListInventoryChangeData FarmerInventoryChanges = new ListInventoryChangeData();
        public string LocationId;

        [XmlIgnore]
        public GameLocation Location => Game1.getLocationFromName(this.LocationId, false) ?? Game1.getLocationFromName(this.LocationId, true);

        public Transaction()
        {
            this.Time = SDateTime.Now();
        }

        public void Apply(MoneyChangedEventArgs e)
        {
            this.NewMoney = e.NewMoney;
            this.OldMoney = e.OldMoney;
        }
    }

    [Serializable]
    public enum FundsType
    {
        Split,
        Merge,
    }

    [Serializable]
    public class ListInventoryChangeData : List<InventoryChangeData>
    {
        public void Apply(InventoryChangedEventArgs e)
        {
            var change = new InventoryChangeData();
            change.Apply(e);
            Add(change);
        }
    }

    [Serializable]
    public class InventoryChangeData
    {
        public int Index;

        public Item OldItem;
        public Item NewItem;

        public int OldStack;
        public int NewStack;

        public bool QuantityChanged;

        public void Apply(InventoryChangedEventArgs e)
        {
            this.Index = e.Index;
            this.OldItem = e.OldItem;
            this.NewItem = e.NewItem;
            this.OldStack = e.OldStack;
            this.NewStack = e.NewStack;
            this.QuantityChanged = e.QuantityChanged;
        }
    }
}
