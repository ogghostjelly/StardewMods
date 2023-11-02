using System;
using System.Collections.Generic;
using StardewValley;
using StardewValley.Tools;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using SObject = StardewValley.Object;
using Netcode;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Trackers
{
    /// <summary>
    /// Detects when a players inventory changes.
    /// </summary>
    public class InventoryModifiedTracker : Tracker<InventoryModifiedEventArgs>
    {
        public InventoryModifiedTracker(IModHelper Helper, IMonitor Monitor)
            : base(Helper, Monitor)
        {
            Helper.ConnectFarmerInitialize(InitializeFarmer);
        }

        private void InitializeFarmer(Farmer farmer)
        {
            farmer.items.OnElementChanged += (list, index, oldValue, newValue) =>
            {
                FarmerItemsChanged(farmer, index, oldValue, newValue);
            };

            for (int i = 0; i < farmer.items.Count; i++)
            {
                UpdateConnection(farmer, i, farmer.items[i], farmer.items[i]);
            }
        }

        private void UpdateConnection(Farmer farmer, int index, Item oldItem, Item newItem)
        {
            void stack_fieldChangeEvent(NetInt field, int oldStack, int newStack)
                => InventoryItemStackChanged(farmer, index, oldItem, newItem, oldStack, newStack);

            // Disconnect oldValue
            if (oldItem != null && oldItem is SObject)
                ((SObject)oldItem).stack.fieldChangeEvent -= stack_fieldChangeEvent;
            // Connect newValue
            if (newItem != null && newItem is SObject)
                ((SObject)newItem).stack.fieldChangeEvent += stack_fieldChangeEvent;
        }

        private void FarmerItemsChanged(Farmer farmer, int index, Item oldValue, Item newValue)
        {
            UpdateConnection(farmer, index, oldValue, newValue);

            OnFired(new InventoryModifiedEventArgs(
                Player: farmer,
                Index: index,
                OldItem: oldValue,
                NewItem: newValue,
                OldStack: oldValue != null ? oldValue.Stack : -1,
                NewStack: newValue != null ? newValue.Stack : -1,
                QuantityChanged: false));
        }

        private void InventoryItemStackChanged(Farmer farmer, int index, Item oldItem, Item newItem, int oldStack, int newStack)
        {
            OnFired(new InventoryModifiedEventArgs(
                Player: farmer,
                Index: index,
                OldItem: oldItem,
                NewItem: newItem,
                OldStack: oldStack,
                NewStack: newStack,
                QuantityChanged: true));
        }

        private new void OnFired(InventoryModifiedEventArgs args)
        {
            // Causes problems if the error propogates into sdv source code
            // so we catch it here and print it
            try
            {
                base.OnFired(args);
            }
            catch (Exception e)
            {
                Monitor.Log(e.ToString(), LogLevel.Error);
            }
        }
    }
}
