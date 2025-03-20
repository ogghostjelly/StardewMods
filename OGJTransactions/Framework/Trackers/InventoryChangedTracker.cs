using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewValley.Inventories;
using OGJTransactions.Framework.Utils;
using StardewValley;
using Netcode;
using System.Xml.Serialization;

namespace OGJTransactions.Framework.Trackers
{
    public class InventoryChangedEventArgs : TrackerEventArgs
    {
        public readonly int Index;

        public readonly Item OldItem;
        public readonly Item NewItem;

        public readonly int OldStack;
        public readonly int NewStack;

        public readonly bool QuantityChanged;

        public InventoryChangedEventArgs(int index, Item oldItem, Item newItem, int oldStack, int newStack, bool quantityChanged)
        {
            this.Index = index;

            this.OldItem = oldItem;
            this.NewItem = newItem;

            this.OldStack = oldStack;
            this.NewStack = newStack;

            this.QuantityChanged = quantityChanged;
        }

        public override string ToDebugString() => this.QuantityChanged ?
                $"Inventory quantity changed at index `{this.Index}` from `{this.OldItem?.DisplayName}*{this.OldStack}` to `{this.NewItem?.DisplayName}*{this.NewStack}`" :
                $"Inventory slot changed at index `{this.Index}` from `{this.OldItem?.DisplayName}*{this.OldItem?.Stack}` to `{this.NewItem?.DisplayName}*{this.NewItem?.Stack}`";
    }

    /// <summary>
    /// Tracks when the inventory changes.
    /// </summary>
    public sealed class InventoryChangedTracker : Tracker<InventoryChangedEventArgs>
    {
        public InventoryChangedTracker(IModHelper helper, IMonitor monitor, Inventory inventory) : base(helper, monitor)
        {
            var slotChanged = new InventorySlotChangedTracker(Helper, Monitor, inventory);
            var stackChanged = new InventoryStackChangedTracker(Helper, Monitor, slotChanged, inventory);

            slotChanged.Fired += SlotChanged_Fired;
            stackChanged.Fired += StackChanged_Fired;
        }

        void SlotChanged_Fired(object? sender, InventorySlotChangedEventArgs e)
        {
            OnFired(new InventoryChangedEventArgs(
                index: e.Index,
                oldItem: e.OldItem,
                newItem: e.NewItem,
                oldStack: e.OldItem?.Stack ?? 0,
                newStack: e.NewItem?.Stack ?? 0,
                quantityChanged: false
            ));
        }

        void StackChanged_Fired(object? sender, InventoryStackChangedEventArgs e)
        {
            OnFired(new InventoryChangedEventArgs(
                index: e.Index,
                oldItem: e.Item,
                newItem: e.Item,
                oldStack: e.OldStack,
                newStack: e.NewStack,
                quantityChanged: true
            ));
        }
    }

    public class InventoryStackChangedEventArgs : TrackerEventArgs
    {
        public readonly int Index;
        public readonly Item Item;
        public readonly int OldStack;
        public readonly int NewStack;

        public InventoryStackChangedEventArgs(int index, Item item, int oldStack, int newStack)
        {
            this.Index = index;
            this.Item = item;
            this.OldStack = oldStack;
            this.NewStack = newStack;
        }

        public override string ToDebugString() => $"Inventory quantity changed at index `{this.Index}` from `{this.Item?.DisplayName}*{this.OldStack}` to `{this.Item?.DisplayName}*{this.NewStack}`";
    }

    /// <summary>
    /// Tracks when a stack size changes in an inventory.
    /// Does not detect slot changes, see `InventorySlotChangedTracker` or `InventoryChangedTracker` instead.
    /// </summary>
    public sealed class InventoryStackChangedTracker : Tracker<InventoryStackChangedEventArgs>
    {
        public Dictionary<Item, FieldChange<NetInt, int>> connections
            = new Dictionary<Item, FieldChange<NetInt, int>>();

        public InventoryStackChangedTracker(IModHelper helper, IMonitor monitor, InventorySlotChangedTracker slotChanged, Inventory inventory) : base(helper, monitor)
        {
            slotChanged.Fired += SlotChanged_Fired;

            for (var index = 0; index < inventory.Count; index++)
            {
                ConnectItem(index, inventory[index]);
            }
        }

        void SlotChanged_Fired(object? sender, InventorySlotChangedEventArgs e)
        {
            if (e.OldItem != e.NewItem)
            {
                DisconnectItem(e.OldItem);
                ConnectItem(e.Index, e.NewItem);
            }
        }

        void DisconnectItem(Item item)
        {
            if (item == null || !connections.ContainsKey(item))
            {
                return;
            }

            item.stack.fieldChangeEvent -= connections[item];
            connections.Remove(item);
        }

        void ConnectItem(int index, Item item)
        {
            if (item == null)
            {
                return;
            }

            void connection(NetInt field, int oldValue, int newValue)
            {
                OnFired(new InventoryStackChangedEventArgs(
                    index: index,
                    item: item,
                    oldStack: oldValue,
                    newStack: newValue
                ));
            }

            item.stack.fieldChangeEvent += connection;
            this.connections.Add(item, connection);
        }
    }

    public class InventorySlotChangedEventArgs : TrackerEventArgs
    {
        public readonly int Index;
        public readonly Item OldItem;
        public readonly Item NewItem;

        public InventorySlotChangedEventArgs(int index, StardewValley.Item oldItem, StardewValley.Item newItem)
        {
            this.Index = index;
            this.OldItem = oldItem;
            this.NewItem = newItem;
        }

        public override string ToDebugString() => $"Inventory slot changed at index `{this.Index}` from `{this.OldItem?.DisplayName}*{this.OldItem?.Stack}` to `{this.NewItem?.DisplayName}*{this.NewItem?.Stack}`";
    }

    /// <summary>
    /// Tracks when a slot in an inventory has changed.
    /// Does not detect stack size changes, see `InventoryStackChangedTracker` or `InventoryChangedTracker` instead.
    /// </summary>
    public sealed class InventorySlotChangedTracker : Tracker<InventorySlotChangedEventArgs>
    {
        public InventorySlotChangedTracker(IModHelper helper, IMonitor monitor, Inventory inventory) : base(helper, monitor)
        {
            inventory.OnSlotChanged += Inventory_OnSlotChanged;
            inventory.OnInventoryReplaced += Inventory_OnInventoryReplaced;
        }

        void Inventory_OnSlotChanged(Inventory inventory, int index, StardewValley.Item before, StardewValley.Item after)
        {
            OnFired(new InventorySlotChangedEventArgs(index: index, oldItem: before, newItem: after));
        }

        void Inventory_OnInventoryReplaced(Inventory inventory, IList<Item> beforeList, IList<Item> afterList)
        {
            for (var index = 0; index  < Math.Max(beforeList.Count, afterList.Count); index++)
            {
                Item oldItem = null;
                if (index < beforeList.Count)
                {
                    oldItem = beforeList[index];
                }

                Item newItem = null;
                if (index < afterList.Count)
                {
                    newItem = afterList[index];
                }

                OnFired(new InventorySlotChangedEventArgs(index: index, oldItem: oldItem, newItem: newItem));
            }
        }
    }
}
