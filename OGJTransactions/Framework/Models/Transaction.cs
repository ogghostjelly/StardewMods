using System;
using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewValley;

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
                (SalableInfo, int)? found = null;

                foreach (var (salable, price, stock) in this.ShopStockInLocation.Stock)
                {
                    Debug.Monitor.Log($"checking {salable.Name} x{stock} {loss} == {price} or {price * Math.Min(5, stock)}");

                    if (loss == price || loss == price * Math.Min(5, stock))
                    {
                        if (found == null)
                        {
                            found = (salable, price);
                        }
                        else
                        {
                            found = null;
                            break;
                        }
                    }
                }

                if (found.HasValue)
                {
                    (SalableInfo salable, int price) = found.Value;
                    yield return $"Bought {salable.DisplayName} x{loss / price} from shop";
                }
            }

            // If the player is in the blacksmith and lost 25 coins
            // then they probably processed a geode
            if (this.Location?.Name == "Blacksmith" && (this.NewMoney - this.OldMoney) == -25)
            {
                yield return $"Processed a geode";
            }

            // If the player is in the submarine and lost 1000 coins
            // then they probably bought the deep-sea fishing tour
            if (this.Location?.Name == "Submarine" && (this.NewMoney - this.OldMoney) == -1000)
            {
                yield return $"Bought Deep-Sea Fishing Tour";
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
}
