using System;
using System.Collections.Generic;
using System.Linq;
using OGJTransactions.Framework.Events;
using OGJTransactions.Framework.Trackers;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
/*
namespace OGJTransactions.Framework
{
    public class Shop
    {
        public readonly string Name;
        private readonly Func<Shop, string, Farmer, Dictionary<ISalable, int[]>> getStock;
        private readonly Func<Shop, string, bool> isInLocation;

        public Shop(
            string name,
            Func<Shop, string, Farmer, Dictionary<ISalable, int[]>> getStock,
            Func<Shop, string, bool> isInLocation)
        {
            this.Name = name;
            this.getStock = getStock;
            this.isInLocation = isInLocation;
        }

        public Dictionary<ISalable, int[]> GetStock(string location, Farmer player) => this.getStock(this, location, player);
        public bool IsInLocation(string location) => this.isInLocation(this, location);
    }

    public static class ShopUtils
    {
        public static IEnumerable<Shop> GetShops()
        {
            if (Game1.CurrentEvent?.festivalShops != null)
            {
                foreach (var kvp in Game1.CurrentEvent?.festivalShops)
                {
                    yield return new Shop(
                        $"Festival{kvp.Key}",
                        (shop, location, player) => kvp.Value,
                        (shop, location) => true);
                }
            }

            yield return new Shop("BlueBoat",
                (shop, location, player) =>
                {
                    if (Game1.getLocationFromName("BeachNightMarket")
                            is BeachNightMarket marketLocation)
                    {
                        return marketLocation.getBlueBoatStock();
                    }
                    return null;
                },
                (shop, location) => location == "BeachNightMarket");

            yield return new Shop("MagicShop",
                (shop, location, player) => {
                    if (Game1.getLocationFromName(location) is BeachNightMarket marketLocation)
                    {
                        return marketLocation.geMagicShopStock();
                    }
                    return null;
                },
                (shop, location) => location == "BeachNightMarket");

            yield return new Shop("Blacksmith",
                (shop, location, player) =>
                {
                    return Utility.getBlacksmithStock();
                },
                (shop, location) => location == "Blacksmith");

            yield return new Shop("BlacksmithUpgrade",
                (shop, location, player) =>
                {
                    return Utility.getBlacksmithUpgradeStock(player);
                },
                (shop, location) => location == "Blacksmith");

            yield return new Shop("AnimalShop",
                (shop, location, player) =>
                {
                    return Utility.getAnimalShopStock();
                },
                (shop, location) => location == "AnimalShop");
            yield return new Shop("Saloon",
                (shop, location, player) =>
                {
                    return Utility.getSaloonStock();
                },
                (shop, location) => location == "Saloon");
            yield return new Shop("AdventureShop",
                (shop, location, player) =>
                {
                     return Utility.getAdventureShopStock();
                },
                (shop, location) => location == "AdventureGuild");
            yield return new Shop("AdventureRecovery",
                (shop, location, player) =>
                {
                    return Utility.getAdventureRecoveryStock();
                },
                (shop, location) => location == "AdventureGuild");
            yield return new Shop("Carpenter",
                (shop, location, player) =>
                {
                    return Utility.getCarpenterStock();
                },
                (shop, location) => location == "ScienceHouse");
            yield return new Shop("Hospital",
                (shop, location, player) =>
                {
                    return Utility.getHospitalStock();
                },
                (shop, location) => location == "Hospital");
            yield return new Shop("Joja",
                (shop, location, player) =>
                {
                    return Utility.getJojaStock();
                },
                (shop, location) => location == "JojaMart");
            yield return new Shop("FishShop",
                (shop, location, player) =>
                {
                    return Utility.getFishShopStock(player);
                },
                (shop, location) => location == "FishShop");
            yield return new Shop("ShadowShop",
                (shop, location, player) =>
                {
                     if (Game1.getLocationFromName(location) is Sewer sewerLocation)
                     {
                         return sewerLocation.getShadowShopStock();
                     }
                     return null;
                },
                (shop, location) => location == "Sewer");
            yield return new Shop("SandyShop",
                (shop, location, player) => {
                    var sandyLocation = Game1.getLocationFromName(location);
                    return Helper.Reflection
                             .GetMethod(sandyLocation, "sandyShopStock")
                             .Invoke<Dictionary<ISalable, int[]>>();
                },
                (shop, location) => location == "SandyHouse");
            yield return new Shop("SeedShop",
                (shop, location, player) => {
                    if (Game1.getLocationFromName(location) is SeedShop seedShopLocation)
                    {
                        return seedShopLocation.shopStock();
                    }
                    return null;
                },
                (shop, location) => location == "SeedShop");
            yield return new Shop("Hat",
                (shop, location, player) => {
                    return Utility.getHatStock();
                },
                (shop, location) => location == "Forest");
            yield return new Shop("TravelingMerchant",
                (shop, location, player) => {
                    return Utility.getTravelingMerchantStock(
                                (int)(Game1.uniqueIDForThisGame +
                                Game1.stats.DaysPlayed));
                },
                (shop, location)
                    => (location == "Forest" && Game1.getLocationFromName(location) is Forest forest && forest.travelingMerchantDay) ||
                        location == "BeachNightMarket");
            yield return new Shop("DwarfShop",
                (shop, location, player) =>
                {
                    return Utility.getDwarfShopStock();
                },
                (shop, location) => location == "Mine");
        }

        private static IModHelper Helper;
        private static IMonitor Monitor;
        public static ShopStockChangedTracker stockChangedTracker;

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;
            stockChangedTracker = new ShopStockChangedTracker(Helper, Monitor);

            History.InitHistory();
        }

        public static IEnumerable<Shop> GetShopsInLocation(string location)
        {
            foreach (var shop in GetShops())
            {
                if (shop.IsInLocation(location))
                {
                    yield return shop;
                }
            }
        }

        public static class History
        {
            private static Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, int[]>>> previousStocks
                = new Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, int[]>>>();

            internal static void InitHistory()
            {
                stockChangedTracker.Fired += OnStockChanged;
            }

            private static void OnStockChanged(object sender, ShopStockChangedEventArgs e)
            {
                var key = (e.Location.Name, e.Player);
                if (!previousStocks.ContainsKey(key))
                {
                    previousStocks.Add(key, new Dictionary<string, Dictionary<ISalable, int[]>>());
                }

                previousStocks[key][e.Shop.Name]
                    = e.OldStock;
            }

            internal static Dictionary<ISalable, int[]> GetPreviousStock(string location, Farmer player, string shop)
            {
                if (!previousStocks.ContainsKey((location, player)))
                {
                    return null;
                }

                if (!previousStocks[(location, player)].ContainsKey(shop))
                {
                    return null;
                }

                return previousStocks[(location, player)][shop];
            }
        }
    }
}
*/