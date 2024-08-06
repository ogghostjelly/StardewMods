using StardewValley;
using SObject = StardewValley.Object;

namespace OGJTransactions.Framework.Models.Info
{
    public class ItemInfo
    {
        public string Name;
        public int Stack;
        public int Quality;

        public ItemInfo()
        {
        }

        public string GetQualityName()
        {
            switch (this.Quality)
            {
                case 1: return "Silver";
                case 2: return "Gold";
                case 3:
                case 4: return "Iridium";
                default: return "None";
            }
        }

        public ItemInfo(Item item)
        {
            this.Name = item.Name;
            this.Stack = item.Stack;
            this.Quality = item is SObject obj ? obj.Quality : -1;
        }
    }
}
