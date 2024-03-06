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
        private Dictionary<SObject, NetFieldBase<int, NetInt>.FieldChange> connections
                = new Dictionary<SObject, NetFieldBase<int, NetInt>.FieldChange>();

        public InventoryModifiedTracker(IModHelper Helper, IMonitor Monitor)
            : base(Helper, Monitor)
        {
            FarmerInitializer.Connect(InitializeFarmer);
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

            if (oldItem != null && oldItem is SObject oldObj && connections.ContainsKey(oldObj))
            {
                oldObj.stack.fieldChangeEvent -= connections[oldObj];
                connections.Remove(oldObj);
            }

            if (newItem != null && newItem is SObject newObj && !connections.ContainsKey(newObj))
            {
                newObj.stack.fieldChangeEvent += stack_fieldChangeEvent;
                connections.Add(newObj, stack_fieldChangeEvent);
            }
        }

        private void FarmerItemsChanged(Farmer farmer, int index, Item oldValue, Item newValue)
        {
            UpdateConnection(farmer, index, oldValue, newValue);

            OnFired(new InventoryModifiedEventArgs(
                player: farmer,
                index: index,
                oldItem: oldValue,
                newItem: newValue,
                oldStack: oldValue != null ? oldValue.Stack : -1,
                newStack: newValue != null ? newValue.Stack : -1,
                quantityChanged: false));
        }

        private void InventoryItemStackChanged(Farmer farmer, int index, Item oldItem, Item newItem, int oldStack, int newStack)
        {
            OnFired(new InventoryModifiedEventArgs(
                player: farmer,
                index: index,
                oldItem: oldItem,
                newItem: newItem,
                oldStack: oldStack,
                newStack: newStack,
                quantityChanged: true));
        }
    }
}
