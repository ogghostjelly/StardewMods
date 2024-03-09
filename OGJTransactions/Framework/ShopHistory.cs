using System.Collections.Generic;
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Locations;

namespace OGJTransactions.Framework
{
    /// <summary>
    /// Tracks the items, stocks, and prices of shops in-game.
    /// Used to view items that were in the shop before a transaction was made.
    /// </summary>
    internal static class ShopHistory
    {
        private static IModHelper Helper;
        private static IMonitor Monitor;

        private static Dictionary<string, Dictionary<Farmer, Dictionary<ISalable, int[]>[][]>> shopHistory
            = new Dictionary<string, Dictionary<Farmer, Dictionary<ISalable, int[]>[][]>>();

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;

            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
            Helper.Events.GameLoop.ReturnedToTitle += GameLoop_ReturnedToTitle;
        }

        private static void GameLoop_ReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
        {
            shopHistory.Clear();
        }

        private static bool CompareStocks(Dictionary<ISalable, int[]> a, Dictionary<ISalable, int[]> b)
        {
            if (a == null) return b == null;
            if (b == null) return a == null;

            return a.Count == b.Count && a.Keys.All((k) =>
            {
                return b.Keys.Any((l) =>
                {
                    return l.Name == k.Name && (
                        a[k][0] == b[l][0] &&
                        a[k][1] == b[l][1]
                    );
                });
            });
        }

        private static void GameLoop_UpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
            {
                return;
            }

            foreach (var player in Game1.getOnlineFarmers())
            {
                var location = player.currentLocation.Name;
                if (!shopHistory.ContainsKey(location))
                {
                    shopHistory.Add(location, new Dictionary<Farmer, Dictionary<ISalable, int[]>[][]>());
                }

                var currentShops = GetShopsInLocation(location, player);
                if (!shopHistory[location].ContainsKey(player))
                {
                    shopHistory[location].Add(player, new Dictionary<ISalable, int[]>[currentShops.Length][]);
                }

                var cachedShops = shopHistory[location][player];

                for (var i = 0; i < cachedShops.Length; i++)
                {
                    if (cachedShops[i] == null)
                    {
                        cachedShops[i] = new Dictionary<ISalable, int[]>[2];
                    }

                    if (!CompareStocks(currentShops[i], cachedShops[i][0]))
                    {
                        cachedShops[i][1] = cachedShops[i][0];
                        cachedShops[i][0] = currentShops[i];
                    }
                }
            }
        }

        public static Dictionary<ISalable, int[]>[] GetCurrentCachedShops(string location, Farmer player)
        {
            return GetShopsFromHistory(location, player, 0);
        }

        public static Dictionary<ISalable, int[]>[] GetPreviousCachedShops(string location, Farmer player)
        {
            return GetShopsFromHistory(location, player, 1);
        }

        /// <summary>
        /// Gets the shops from that point in history.
        /// If that point of history doesn't exist, get's the closest possible point in history
        /// </summary>
        /// <returns>The shops from history.</returns>
        /// <param name="location">Location.</param>
        /// <param name="player">Player.</param>
        /// <param name="index">Index.</param>
        public static Dictionary<ISalable, int[]>[] GetShopsFromHistory(string location, Farmer player, int index)
        {
            return shopHistory?[location]?[player]?.Aggregate(new List<Dictionary<ISalable, int[]>>(), (list, value) =>
            {
                var validIndex = index;
                while (value[validIndex] == null && validIndex > 0)
                {
                    validIndex -= 1;
                }

                if (value[validIndex] != null)
                {
                    list.Add(value[validIndex]);
                }
                return list;
            }).ToArray();
        }

        public static Dictionary<ISalable, int[]>[] GetShopsInLocation(string name, Farmer player)
        {
            switch (name)
            {
                case "Temp":
                    return Game1.CurrentEvent?.festivalShops?.Values.ToArray();
                case "BeachNightMarket":
                    if (Game1.getLocationFromName(name) is BeachNightMarket marketLocation)
                    {
                        return new Dictionary<ISalable, int[]>[]
                        {
                            marketLocation.getBlueBoatStock(),
                            marketLocation.geMagicShopStock(),
                            Utility.getTravelingMerchantStock((int)(Game1.uniqueIDForThisGame + Game1.stats.DaysPlayed)),
                        };
                    }
                    return null;
                case "Blacksmith":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getBlacksmithStock(),
                        Utility.getBlacksmithUpgradeStock(player)
                    };
                case "AnimalShop":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getAnimalShopStock()
                    };
                case "Saloon":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getSaloonStock(),
                    };
                case "AdventureGuild":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getAdventureShopStock(),
                        Utility.getAdventureRecoveryStock(),
                    };
                case "ScienceHouse":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getCarpenterStock(),
                    };
                case "Hospital":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getHospitalStock(),
                    };
                case "JojaMart":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getJojaStock(),
                    };
                case "FishShop":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getFishShopStock(player),
                    };
                case "Sewer":
                    if (Game1.getLocationFromName("Sewer") is Sewer sewerLocation)
                    {
                        return new Dictionary<ISalable, int[]>[]
                        {
                            sewerLocation.getShadowShopStock(),
                        };
                    }
                    return null;
                case "SandyHouse":
                    var sandyLocation = Game1.getLocationFromName("SandyHouse");
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Helper.Reflection
                            .GetMethod(sandyLocation, "sandyShopStock")
                            .Invoke<Dictionary<ISalable, int[]>>(),
                    };
                case "SeedShop":
                    if (Game1.getLocationFromName("SeedShop") is SeedShop seedShopLocation)
                    {
                        return new Dictionary<ISalable, int[]>[]
                        {
                            seedShopLocation.shopStock(),
                        };
                    }
                    return null;
                case "Forest":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getHatStock(),
                        (
                            Game1.getLocationFromName("Forest") is Forest forest && forest.travelingMerchantDay ?
                            Utility.getTravelingMerchantStock((int)(Game1.uniqueIDForThisGame + Game1.stats.DaysPlayed)) :
                            new Dictionary<ISalable, int[]>()
                        ),
                    };
                case "Mine":
                    return new Dictionary<ISalable, int[]>[]
                    {
                        Utility.getDwarfShopStock(),
                    };
                default:
                    return new Dictionary<ISalable, int[]>[0];
            }
        }
    }
}