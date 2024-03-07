using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Locations;
using StardewValley.Quests;
using SObject = StardewValley.Object;

namespace OGJTransactions.Framework.Models
{
    /// <summary>
    /// An exchange of monetary goods.
    /// </summary>
    public class Transaction
    {
        public SDateTime Time;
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
        public List<QuestInfo> ClaimedQuests = new List<QuestInfo>();
        public LocationInfo Location;

        public Transaction()
        {
            this.Time = SDateTime.Now();
        }

        public virtual void OnAdding(Farmer player)
        {
            this.Location = new LocationInfo(player.currentLocation);
        }

        public string GetTitle()
        {
            return $"{this.NewMoney - this.OldMoney: $0,0;-$#,#} {char.ToUpper(this.Time.Season.First())}{this.Time.Day} Y{this.Time.Year} at {this.Time.ToTimeString()}";
        }
        
        public IEnumerable<string> GetNotes()
        {
            yield return $"{this.NewMoney - this.OldMoney:+$0,0;-$#,#} from ${this.OldMoney:n0} to ${this.NewMoney:n0}";

            if (this.Location != null)
            {
                yield return $"Located in {this.Location.GetDisplayName()}";
            }

            // hacky way to detect geode processing
            // since all the geode process logic is handled on the client
            // this is one of the only ways to do it
            if (this.Location?.Name == "Blacksmith" && (this.NewMoney - this.OldMoney) == -25)
            {
                yield return $"Processed a geode";
            }

            Utility.getBlacksmithStock();

            foreach (var value in this.InventoryInfo)
            {
                var change = value.NewStack - value.OldStack;
                yield return $"{(change >= 0 ? "Bought" : "Sold")} {(value.Quality > 0 ? $"{value.GetQualityName()} " : "")}{value.Name} x{Math.Abs(change)}";
            }

            foreach (var value in this.SoldShippingBinItems)
            {
                yield return $"Sold {(value.Quality > 0 ? $"{value.GetQualityName()} " : "")}{value.Name} x{Math.Abs(value.Stack)} in the shipping bin";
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

            foreach (var value in this.ClaimedQuests)
            {
                yield return $"Claimed quest \"{value.Name}\"";
            }
        }

    }

    public class LocationInfo
    {
        public readonly string Name;

        [JsonConstructor]
        public LocationInfo(string name)
        {
            this.Name = name;
        }

        public string GetDisplayName()
        {
            var builder = new StringBuilder();

            foreach (var ch in this.Name)
            {
                if (Char.IsUpper(ch))
                {
                    builder.Append(' ').Append(ch);
                }
                else
                {
                    builder.Append(ch);
                }
            }

            return builder.ToString().Trim();
        }
        
        public LocationInfo(GameLocation location)
            : this(location.Name)
        {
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
                case 3: return "Iridium";
                default: return "None";
            }
        }

        public ItemInfo(Item item)
            : this(item.Name, item.Stack, item is SObject obj ? obj.Quality : -1) { }
    }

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

    public class ShippingBinItemInfo : ItemInfo
    {
        public ShippingBinItemInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ShippingBinItemInfo(string name, int stack, int quality) : base(name, stack, quality)
        {
        }
    }

    public class ToolUpgradeInfo : ItemInfo
    {
        public ToolUpgradeInfo(Item item) : base(item)
        {
        }

        [JsonConstructor]
        public ToolUpgradeInfo(string name, int stack, int quality) : base(name, stack, quality)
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

    public class QuestInfo
    {
        public readonly string Name;

        [JsonConstructor]
        public QuestInfo(string name)
        {
            this.Name = name;
        }

        public QuestInfo(IQuest quest)
            : this(quest.GetName()) { }
    }
}
