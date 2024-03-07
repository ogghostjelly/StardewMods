using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using StardewModdingAPI;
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
        public StockInfo ShopStockInLocation;

        public Transaction()
        {
            this.Time = SDateTime.Now();
        }

        public virtual void OnAdding(IModHelper helper, Farmer player)
        {
            this.Location = new LocationInfo(player.currentLocation);
            this.ShopStockInLocation = new StockInfo(helper, player, player.currentLocation);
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

            if (this.ShopStockInLocation?.Stock != null &&
                !UpgradedTools.Any() &&
                !UpgradedHouses.Any() &&
                !SoldFarmAnimals.Any() &&
                !BoughtFarmAnimals.Any() &&
                !InventoryInfo.Any() &&
                !SoldShippingBinItems.Any() &&
                !BoughtBuildings.Any() &&
                !SoldBuildings.Any() &&
                !ClaimedQuests.Any())
            {
                // If the amount of money the player lost
                // is equivalent to the price of an item in the shop,
                // then the player must've bought that item.
                //
                // if multiple items have the same price,
                // then we don't do anything.
                //
                // the player can also buy items in bulk (5 at a time)
                // so we account for that.

                int loss = (this.OldMoney - this.NewMoney);
                int multiplier;
                (StockInfo.SalableInfo, int)? found;

                void updateFound()
                {
                    (StockInfo.SalableInfo, int)? match = null;

                    foreach (var (salable, price) in this.ShopStockInLocation.Stock)
                    {
                        if (loss == price * multiplier)
                        {
                            if (match == null)
                            {
                                match = (salable, price);
                            }
                            else
                            {
                                found = null;
                                return;
                            }
                        }
                    }

                    found = match;
                }

                multiplier = 1;
                updateFound();
                if (!found.HasValue)
                {
                    multiplier = 5;
                    updateFound();
                }

                if (found.HasValue)
                {
                    (StockInfo.SalableInfo salable, int price) = found.Value;
                    yield return $"Bought {salable.DisplayName} x{loss / price} from shop";
                }
            }

            // If the player is in the blacksmith and lost 25 coins
            // then they probably processed a geode
            if (this.Location?.Name == "Blacksmith" && (this.NewMoney - this.OldMoney) == -25)
            {
                yield return $"Processed a geode";
            }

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
                yield return $"Bought {value.Name} tool upgrade";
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

    public class StockInfo
    {
        public class SalableInfo
        {
            public readonly string Name;
            public readonly string DisplayName;
            public readonly int Stack;
            public readonly string Description;

            [JsonConstructor]
            public SalableInfo(string name, string displayName, int stack, string description)
            {
                this.Name = name;
                this.DisplayName = displayName;
                this.Stack = stack;
                this.Description = description;
            }

            public SalableInfo(ISalable salable)
                : this(salable.Name, salable.DisplayName, salable.Stack, salable.getDescription())
            {
            }
        }

        public readonly List<(SalableInfo, int)> Stock = new List<(SalableInfo, int)>();

        [JsonConstructor]
        public StockInfo(List<(SalableInfo, int)> stock)
        {
            this.Stock = stock;
        }

        public StockInfo(IModHelper helper, Farmer player, GameLocation location)
        {
            /*
            if (location.Name == "QiNutRoom")
            {
                this.AddToStock(Utility.GetQiChallengeRewardStock(player));
            }
            if (location.Name == "Club")
            {
                this.AddToStock(Utility.getQiShopStock());
            }*/
            if (location.Name == "Blacksmith")
            {
                this.AddToStock(Utility.getBlacksmithStock());
                this.AddToStock(Utility.getBlacksmithUpgradeStock(player));
            }
            if (location.Name == "AnimalShop")
            {
                this.AddToStock(Utility.getAnimalShopStock());
            }
            if (location.Name == "Saloon")
            {
                this.AddToStock(Utility.getSaloonStock());
            }
            if (location.Name == "AdventureGuild")
            {
                this.AddToStock(Utility.getAdventureRecoveryStock());
                this.AddToStock(Utility.getAdventureShopStock());
            }
            if (location.Name == "ScienceHouse")
            {
                this.AddToStock(Utility.getCarpenterStock());
            }
            if (location.Name == "Hospital")
            {
                this.AddToStock(Utility.getHospitalStock());
            }
            if (location.Name == "JojaMart")
            {
                this.AddToStock(Utility.getJojaStock());
            }
            if (location.Name == "FishShop")
            {
                this.AddToStock(Utility.getFishShopStock(player));
            }
            if (location.Name == "SandyShop")
            {
                var sandyShopStock = helper.Reflection
                    .GetMethod(location, "sandyShopStock")
                    .Invoke<Dictionary<ISalable, int[]>>();

                this.AddToStock(sandyShopStock);
            }
            if (location.Name == "SeedShop" && Game1.getLocationFromName("SeedShop") is SeedShop seedShop)
            {
                this.AddToStock(seedShop.shopStock());
            }
            if (location.Name == "Forest" || location.Name == "BeachNightMarket")
            {
                this.AddToStock(Utility.getTravelingMerchantStock((int)(Game1.uniqueIDForThisGame + Game1.stats.DaysPlayed)));
            }
            if (location.Name == "Forest")
            {
                this.AddToStock(Utility.getHatStock());
            }
            if (location.Name == "Mine" && player.canUnderstandDwarves)
            {
                this.AddToStock(Utility.getDwarfShopStock());
            }
        }

        private void AddToStock(Dictionary<ISalable, int[]> stock)
        {
            foreach (var kvp in stock)
            {
                this.Stock.Add((new SalableInfo(kvp.Key), kvp.Value.First()));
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
