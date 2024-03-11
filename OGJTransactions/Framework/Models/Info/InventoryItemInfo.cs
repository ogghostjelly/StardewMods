using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class InventoryItemInfo : ItemInfo
    {
        public readonly int OldStack;
        public readonly int NewStack;

        [JsonConstructor]
        public InventoryItemInfo(string name, int stack, int quality, int oldStack, int newStack) : base(name, stack, quality)
        {
            this.OldStack = oldStack;
            this.NewStack = newStack;
        }

        public InventoryItemInfo(Item item, int oldStack, int newStack) : base(item)
        {
            this.OldStack = oldStack;
            this.NewStack = newStack;
        }
    }
}
