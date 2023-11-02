using System;
using StardewValley;


namespace OGJTransactions.Framework.Events
{
    public class InventoryModifiedEventArgs : EventArgs
    {
        /// <summary>
        /// The player whose inventory got modified.
        /// </summary>
        public readonly Farmer Player;
        /// <summary>
        /// The index of the item slot that got modified.
        /// </summary>
        public readonly int Index;
        /// <summary>
        /// The item in the slot before the modification.
        /// </summary>
        public readonly Item OldItem;
        /// <summary>
        /// The item in the slot after the modification.
        /// </summary>
        public readonly Item NewItem;
        /// <summary>
        /// The stack size before the modification.
        /// </summary>
        public readonly int OldStack;
        /// <summary>
        /// The stack size after the modification.
        /// </summary>
        public readonly int NewStack;
        /// <summary>
        /// The quantity changed.
        /// </summary>
        public readonly bool QuantityChanged;


        public InventoryModifiedEventArgs(
            Farmer Player,
            int Index,
            Item OldItem,
            Item NewItem,
            int OldStack,
            int NewStack,
            bool QuantityChanged)
        {
            this.Player = Player;
            this.Index = Index;
            this.OldItem = OldItem;
            this.NewItem = NewItem;
            this.OldStack = OldStack;
            this.NewStack = NewStack;
            this.QuantityChanged = QuantityChanged;
        }
    }
}
