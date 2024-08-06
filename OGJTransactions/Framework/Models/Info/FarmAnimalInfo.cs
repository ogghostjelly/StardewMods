using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class FarmAnimalInfo
    {
        public string Name;
        public string DisplayType;

        public FarmAnimalInfo()
        {
        }

        public FarmAnimalInfo(FarmAnimal animal)
        {
            this.Name = animal.Name;
            this.DisplayType = animal.displayType;
        }
    }
}
