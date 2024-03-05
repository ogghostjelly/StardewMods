using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using StardewValley;
using StardewValley.Buildings;

namespace OGJTransactions.Framework.Models
{
    /// <summary>
    /// An exchange of monetary goods.
    /// </summary>
    public class Transaction
    {
        public readonly SDateTime Time;
        public int OldMoney;
        public int NewMoney;
        public List<HouseUpgradeInfo> UpgradedHouses = new List<HouseUpgradeInfo>();
        public List<FarmAnimalInfo> SoldFarmAnimals = new List<FarmAnimalInfo>();
        public List<FarmAnimalInfo> BoughtFarmAnimals = new List<FarmAnimalInfo>();
        public List<InventoryItemInfo> InventoryInfo = new List<InventoryItemInfo>();
        public List<ToolUpgradeInfo> UpgradedTools = new List<ToolUpgradeInfo>();
        public List<ShippingBinItemInfo> SoldShippingBinItems = new List<ShippingBinItemInfo>();
        public List<BuildingInfo> BoughtBuildings = new List<BuildingInfo>();
        public List<BuildingInfo> SoldBuildings = new List<BuildingInfo>();

        public Transaction()
        {
            this.Time = SDateTime.Now();
        }

        public string GetTitle()
        {
            return $"${this.NewMoney - this.OldMoney: 0;-#}, {char.ToUpper(this.Time.Season.First())}{this.Time.Day}Y{this.Time.Year} at {this.Time.ToTimeString()}";
        }

        public string GetMoneySummary()
        {
            return $"${this.NewMoney - this.OldMoney:+0;-#}, from ${this.OldMoney:n0} to ${this.NewMoney:n0}";
        }

        public IEnumerable<string> GetNotes()
        {
            foreach (var value in this.InventoryInfo)
            {
                var change = value.NewStack - value.OldStack;
                yield return $"{(change >= 0 ? "Bought" : "Sold")} {value.Name} {change:+0;-#}";
            }

            foreach (var value in this.SoldShippingBinItems)
            {
                yield return $"Sold {value.Name} {-value.Stack:+0;-#} in the shipping bin";
            }

            foreach (var value in this.BoughtBuildings)
            {
                yield return $"Bought building {value.BuildingType}";
            }

            foreach (var value in this.SoldBuildings)
            {
                yield return $"Sold building {value.BuildingType}";
            }

            foreach (var value in this.UpgradedHouses)
            {
                yield return $"Upgraded house from {value.OldLevel} to {value.NewLevel}";
            }

            foreach (var value in this.BoughtFarmAnimals)
            {
                yield return $"Bought animal {value.DisplayType} named \"{value.Name}\"";
            }

            foreach (var value in this.SoldFarmAnimals)
            {
                yield return $"Sold animal {value.DisplayType} named \"{value.Name}\"";
            }

            foreach (var value in this.UpgradedTools)
            {
                yield return $"Bought tool upgrade for {value.Name}";
            }
        }

    }

    public class HouseUpgradeInfo
    {
        public readonly int OldLevel;
        public readonly int NewLevel;

        public HouseUpgradeInfo(int oldLevel, int newLevel)
        {
            this.OldLevel = oldLevel;
            this.NewLevel = newLevel;
        }
    }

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

    public class ItemInfo
    {
        public readonly string Name;
        public readonly int Stack;

        [JsonConstructor]
        public ItemInfo(string name, int stack)
        {
            this.Name = name;
            this.Stack = stack;
        }

        public ItemInfo(Item item)
            : this(item.Name, item.Stack) { }
    }

    public class InventoryItemInfo : ItemInfo
    {
        public readonly int OldStack;
        public readonly int NewStack;

        [JsonConstructor]
        public InventoryItemInfo(string name, int stack, int oldStack, int newStack) : base(name, stack)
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

    public class ShippingBinItemInfo : ItemInfo
    {
        public ShippingBinItemInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ShippingBinItemInfo(string name, int stack) : base(name, stack)
        {
        }
    }

    public class ToolUpgradeInfo : ItemInfo
    {
        public ToolUpgradeInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ToolUpgradeInfo(string name, int stack) : base(name, stack)
        {
        }
    }

    public class BuildingInfo
    {
        public readonly string BuildingType;

        [JsonConstructor]
        public BuildingInfo(string buildingType)
        {
            this.BuildingType = buildingType;
        }

        public BuildingInfo(Building building)
            : this(building.buildingType) { }
    }
}
