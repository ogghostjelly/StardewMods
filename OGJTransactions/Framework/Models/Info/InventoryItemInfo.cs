using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class InventoryItemInfo : ItemInfo
    {
        public int OldStack;
        public int NewStack;

        public InventoryItemInfo()
        {
        }

        public InventoryItemInfo(Item item, int oldStack, int newStack) : base(item)
        {
            this.OldStack = oldStack;
            this.NewStack = newStack;
        }
    }
}
