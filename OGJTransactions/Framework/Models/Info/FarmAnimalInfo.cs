using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class FarmAnimalInfo
    {
        public readonly string Name;
        public readonly string DisplayType;

        [JsonConstructor]
        public FarmAnimalInfo(string name, string displayType)
        {
            this.Name = name;
            this.DisplayType = displayType;
        }

        public FarmAnimalInfo(FarmAnimal animal)
            : this(animal.Name, animal.displayType) { }
    }
}
