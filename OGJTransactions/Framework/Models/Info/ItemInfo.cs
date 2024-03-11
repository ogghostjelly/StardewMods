using Newtonsoft.Json;
using StardewValley;
using SObject = StardewValley.Object;

namespace OGJTransactions.Framework.Models.Info
{
    public class ItemInfo
    {
        public readonly string Name;
        public readonly int Stack;
        public readonly int Quality;

        [JsonConstructor]
        public ItemInfo(string name, int stack, int quality)
        {
            this.Name = name;
            this.Stack = stack;
            this.Quality = quality;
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
            : this(item.Name, item.Stack, item is SObject obj ? obj.Quality : -1) { }
    }
}
