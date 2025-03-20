using System;
using System.Collections.Generic;
using System.Linq;
using OGJTransactions.Framework.Models.Info;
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
        public List<ShopStockChangeInfo> ShopPurchases = new List<ShopStockChangeInfo>();
        public Dictionary<string, List<ShopStockInfo>> ShopStockInLocation = new Dictionary<string, List<ShopStockInfo>>();
        public LocationInfo? Location;
        public MaxItemsInfo? MaxItems;
        public List<string> MailSeen = new List<string>();
        public List<string> MailForTomorrow = new List<string>();
        public TotalMoneyGiftedInfo? TotalMoneyGifted;
        public HashSet<(string, string)> DisplayedItems = new HashSet<(string, string)>();

        public Transaction()
        {
            this.Time = SDateTime.Now();
        }

        public virtual void OnAdding(IModHelper helper, Farmer player)
        {
            if (player.currentLocation != null)
            {
                foreach (var shopId in ShopUtils.GetShopsInLocation(player, player.currentLocation.Name))
                {
                    var previousStock = ShopUtils.History
                        .GetPreviousStock(player.currentLocation.Name, player, shopId) ??
                        ShopUtils.GetShopStock(shopId, player.currentLocation, player);

                    if (!this.ShopStockInLocation.ContainsKey(shopId))
                    {
                        this.ShopStockInLocation.Add(shopId, new List<ShopStockInfo>());
                    }

                    foreach (var kvp in previousStock)
                    {
                        this.ShopStockInLocation[shopId].Add(new ShopStockInfo(
                            salable: new SalableInfo(kvp.Key),
                            item: new ItemStockInfo(kvp.Value)
                        ));
                    }
                }

                this.Location = new LocationInfo(player.currentLocation);
            }
        }

        public string GetTitle()
        {
            return $"{this.NewMoney - this.OldMoney: $0,0;-$#,#} {char.ToUpper(this.Time.Season.ToString().First())}{this.Time.Day} Y{this.Time.Year} at {this.Time.ToTimeString()}";
        }

        public IEnumerable<string> GetNotes()
        {
            yield return $"{this.NewMoney - this.OldMoney:+$0,0;-$#,#} from ${this.OldMoney:n0} to ${this.NewMoney:n0}";

            if (this.Location != null)
            {
                yield return $"Located in {this.Location.GetDisplayName()}";
            }
            
            // If the player lost 250 coins and the warp totem was displayed at the beach night market then the warp totem was bought
            bool boughtWarpTotem = (this.NewMoney - this.OldMoney == -250) && this.DisplayedItems.Contains(("BeachNightMarket", "(O)688"));
            
            if (this.ShopStockInLocation.Any() &&
                !boughtWarpTotem &&
                !this.UpgradedTools.Any() &&
                !this.UpgradedHouses.Any() &&
                !this.SoldFarmAnimals.Any() &&
                !this.BoughtFarmAnimals.Any() &&
                !this.InventoryInfo.Any() &&
                !this.SoldShippingBinItems.Any() &&
                !this.BoughtBuildings.Any() &&
                !this.SoldBuildings.Any() &&
                !this.ClaimedQuests.Any() &&
                !this.ShopPurchases.Any() &&
                !this.MailSeen.Any() &&
                this.MaxItems == null &&
                this.TotalMoneyGifted == null)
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

                int loss = this.OldMoney - this.NewMoney;
                (string shopId, ShopStockInfo item)? found = null;

                foreach (var kvp in this.ShopStockInLocation)
                {
                    foreach (var info in kvp.Value)
                    {
                        if (loss == info.Price || loss == info.Price * Math.Min(5, info.Stock))
                        {
                            if (found == null)
                            {
                                found = (kvp.Key, info);
                            }
                            else
                            {
                                found = null;
                                break;
                            }
                        }
                    }
                }

                if (found.HasValue)
                {
                    yield return $"Bought {found.Value.item.DisplayName} x{loss / found.Value.item.Price} from {found.Value.shopId}";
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

            if (boughtWarpTotem) {
                yield return $"Bought Farm Warp from Shrouded Figure";
            }

            foreach (var value in this.BoughtBuildings)
            {
                yield return $"Bought building {value.BuildingType}";
            }

            foreach (var value in this.UpgradedTools)
            {
                yield return $"Bought {value.Name} tool upgrade";
            }

            foreach (var value in this.ClaimedQuests)
            {
                yield return $"Claimed quest \"{value.Name}\"";
            }

            foreach (var value in this.UpgradedHouses)
            {
                yield return $"Upgraded house from {value.OldLevel} to {value.NewLevel}";
            }

            // If the backpack got upgraded
            // ignore any inventory change info
            if (this.MaxItems == null)
            {
                foreach (var value in this.InventoryInfo)
                {
                    var change = value.NewStack - value.OldStack;
                    yield return $"{(change >= 0 ? "Bought" : "Sold")} {(value.Quality > 0 ? $"{value.GetQualityName()} " : "")}{value.Name} x{Math.Abs(change)}";
                }
            }
            else
            {
                yield return $"Bought backpack upgrade from {this.MaxItems.OldMaxItems} slots to {this.MaxItems.NewMaxItems} slots";
            }

            foreach (var value in this.ShopPurchases)
            {
                var change = (value.NewItem != null ? value.NewItem.Stock : 0) - (value.OldItem != null ? value.OldItem.Stock : 0);
                if (change < 0 && !(value.ShopId == "ClintUpgrade" && this.UpgradedTools.Any()) )
                {
                    yield return $"Bought {value.DisplayName} x{Math.Abs(change)} from {value.ShopId}";
                }
            }

            foreach (var value in this.SoldShippingBinItems)
            {
                yield return $"Sold {(value.Quality > 0 ? $"{value.GetQualityName()} " : "")}{value.Name} x{Math.Abs(value.Stack)} in the shipping bin";
            }

            foreach (var value in this.SoldBuildings)
            {
                yield return $"Sold building {value.BuildingType}";
            }

            foreach (var value in this.BoughtFarmAnimals)
            {
                yield return $"Bought animal {value.DisplayType} named \"{value.Name}\"";
            }

            foreach (var value in this.SoldFarmAnimals)
            {
                yield return $"Sold animal {value.DisplayType} named \"{value.Name}\"";
            }

            foreach (var value in this.MailSeen)
            {
                yield return $"Received mail `{value}`";
            }

            if (this.MailForTomorrow.Contains("JojaMember%&NL&%"))
            {
                yield return $"Bought Joja Membership";
            }

            if (this.TotalMoneyGifted != null)
            {
                yield return $"Gifted {this.TotalMoneyGifted.NewMoney - this.TotalMoneyGifted.OldMoney: $0,0;-$#,#} to someone";
            }
        }
    }
}
