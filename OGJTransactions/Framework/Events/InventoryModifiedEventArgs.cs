using System;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    public class InventoryModifiedEventArgs : EventArgs
    {
        /// <summary>The player whose inventory got modified.</summary>
        public readonly Farmer Player;
        /// <summary>The index of the item slot that got modified.</summary>
        public readonly int Index;
        /// <summary>The item in the slot before the modification.</summary>
        public readonly Item OldItem;
        /// <summary>The item in the slot after the modification.</summary>
        public readonly Item NewItem;
        /// <summary>The stack size before the modification.</summary>
        public readonly int OldStack;
        /// <summary>The stack size after the modification.</summary>
        public readonly int NewStack;
        /// <summary>Wether the item quantity was changed.</summary>
        public readonly bool QuantityChanged;


        public InventoryModifiedEventArgs(
            Farmer player,
            int index,
            Item oldItem,
            Item newItem,
            int oldStack,
            int newStack,
            bool quantityChanged)
        {
            this.Player = player;
            this.Index = index;
            this.OldItem = oldItem;
            this.NewItem = newItem;
            this.OldStack = oldStack;
            this.NewStack = newStack;
            this.QuantityChanged = quantityChanged;
        }

        public string ToDebugString()
            => $"Inventory Modified | {this.Player.Name} | Slot {this.Index} {(this.QuantityChanged ? "quantity changed" : "modified")}, {(this.OldItem != null ? $"{this.OldItem.Name} x{this.OldStack}" : "null")} -> {(this.NewItem != null ? $"{this.NewItem.Name} x{this.NewStack}" : "null")}";
    }
}
