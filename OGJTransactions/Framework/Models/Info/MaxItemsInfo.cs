using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class MaxItemsInfo
    {
        public int OldMaxItems;
        public int NewMaxItems;

        public MaxItemsInfo()
        {
        }

        public MaxItemsInfo(int oldValue, int newValue)
        {
            this.OldMaxItems = oldValue;
            this.NewMaxItems = newValue;
        }
    }
}
