using System.Collections.Generic;
using System.Linq;
using StardewValley;
using StardewValley.Internal;
using StardewValley.GameData.Shops;
using StardewModdingAPI;
using OGJTransactions.Framework.Trackers;
using System;
using StardewValley.Locations;

namespace OGJTransactions.Framework
{
    public static class ShopUtils
    {
        private static IModHelper Helper;
        private static IMonitor Monitor;

        public static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;

            History.InitHistory();
        }

        public static class History
        {
            private static Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, ItemStockInformation>>> previousStocks
                = new Dictionary<(string location, Farmer player), Dictionary<string, Dictionary<ISalable, ItemStockInformation>>>();

            internal static void InitHistory()
            {
                new ShopStockChangedTracker(Helper, Monitor).Fired += OnStockChanged;
            }

            private static void OnStockChanged(object sender, ShopStockChangedEventArgs e)
            {
                var key = (e.Location.Name, e.Player);
                if (!previousStocks.ContainsKey(key))
                {
                    previousStocks.Add(key, new Dictionary<string, Dictionary<ISalable, ItemStockInformation>>());
                }

                previousStocks[key][e.ShopId]
                    = e.OldStock;
            }

            internal static Dictionary<ISalable, ItemStockInformation> GetPreviousStock(string location, Farmer player, string shop)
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
        
        public static IEnumerable<string> GetShopsInLocation(Farmer player, string locationId)
        {
            switch (locationId)
            {
                case "SeedShop":
                {
                    yield return "SeedShop";
                    break;
                }
                case "AdventureGuild":
                {
                    yield return "AdventureShop";
                    yield return "AdventureGuildRecovery";
                    break;
                }
                case "AnimalShop":
                {
                    yield return "AnimalShop";
                    yield return "PetAdoption";
                    break;
                }
                case "Blacksmith":
                {
                    yield return "Blacksmith";
                    break;
                }
                case "Forest":
                {
                    if (Game1.getLocationFromName("Forest") is Forest forest && forest.travelingMerchantDay)
                    {
                        yield return "Traveler";
                    }
                    if (player.achievements.Count > 0)
                    {
                        yield return "HatMouse";
                    }
                    break;
                }
                case "FishShop":
                {
                    yield return "FishShop";
                    break;
                }
                case "Hospital":
                {
                    yield return "Hospital";
                    break;
                }
                case "Mine":
                {
                    if (player.canUnderstandDwarves)
                    {
                        yield return "Dwarf";
                    }
                    break;
                }
                case "Sewer":
                {
                    yield return "ShadowShop";
                    break;
                }
                case "JojaMart":
                {
                    yield return "Joja";
                    break;
                }
                case "Desert":
                {
                    yield return "DesertTrade";
                    break;
                }
                case "ScienceHouse":
                {
                    yield return "Carpenter";
                    break;
                }
                case "MovieTheater":
                {
                    yield return "BoxOffice";
                    yield return "Concessions";
                    break;
                }
                case "Town":
                {
                    if (Game1.season == Season.Summer && !Game1.isRaining && Game1.Date.DayOfWeek != DayOfWeek.Wednesday)
                    {
                        yield return "IceCreamStand";
                    }
                    if (Utility.getDaysOfBooksellerThisSeason().Contains(Game1.dayOfMonth))
                    {
                        yield return "Bookseller";
                    }
                    break;
                }
                case "Saloon":
                {
                    yield return "Saloon";
                    break;
                }
                case "SandyHouse":
                {
                    yield return "Sandy";
                    break;
                }
                case "IslandSouth":
                {
                    yield return "ResortBar";
                    break;
                }
                case "VolcanoDungeon5":
                {
                    yield return "VolcanoShop";
                    break;
                }
                case "BeachNightMarket":
                {
                    if (Game1.getLocationFromName("BeachNightMarket") is BeachNightMarket beach)
                    {
                        yield return "Traveler";
                        yield return "Festival_NightMarket_DecorationBoat";
                        yield return "Festival_NightMarket_MagicBoat_Day" + beach.getDayOfNightMarket();
                    }
                    break;
                }
                case "Temp":
                {
                    if (Game1.CurrentEvent == null)
                    {
                        break;
                    }

                    switch (Game1.CurrentEvent.id)
                    {
                        case "festival_fall27":
                            yield return "Festival_SpiritsEve_Pierre";
                            break;
                        case "festival_spring13":
                            yield return "Festival_EggFestival_Pierre";
                            break;
                        case "festival_spring24":
                            yield return "Festival_FlowerDance_Pierre";
                            break;
                        case "festival_summer11":
                            yield return "Festival_Luau_Pierre";
                            break;
                        case "festival_summer28":
                            yield return "Festival_DanceOfTheMoonlightJellies_Pierre";
                            break;
                        case "festival_winter8":
                            yield return "Festival_FestivalOfIce_TravelingMerchant";
                            break;
                        case "festival_winter25":
                            yield return "Festival_FeastOfTheWinterStar_Pierre";
                            break;
                    }

                    break;
                }
            }
        }

        /// <summary>Modified decompile of <see cref="ShopBuilder.GetShopStock(string)"/>. Get the inventory to sell for a shop menu.</summary>
        /// <param name="shopId">The shop ID matching the entry in <c>Data/Shops</c>.</param>
        public static Dictionary<ISalable, ItemStockInformation> GetShopStock(string shopId, GameLocation location, Farmer player)
        {
            if (DataLoader.Shops(Game1.content).TryGetValue(shopId, out var shop))
            {
                return GetShopStock(shopId, shop, location, player);
            }
            return new Dictionary<ISalable, ItemStockInformation>();
        }

        /// <summary>Modified decompile of from <see cref="ShopBuilder.GetShopStock(string, ShopData)"/>. Get the inventory to sell for a shop menu.</summary>
        /// <param name="shopId">The shop ID in <c>Data\Shops</c>.</param>
        /// <param name="shop">The shop data from <c>Data\Shops</c>.</param>
        public static Dictionary<ISalable, ItemStockInformation> GetShopStock(string shopId, ShopData shop, GameLocation location, Farmer player)
        {
            Dictionary<ISalable, ItemStockInformation> stock = new Dictionary<ISalable, ItemStockInformation>();
            List<ShopItemData> items = shop.Items;
            if (items != null && items.Count > 0)
            {
                Random shopRandom = Utility.CreateDaySaveRandom();
                HashSet<string> stockedItemIds = new HashSet<string>();
                ItemQueryContext itemQueryContext = new ItemQueryContext(location, player, shopRandom, "getting stock of '" + shopId + "'");
                bool applyPierreStockList = shopId == "SeedShop" && Game1.MasterPlayer.hasOrWillReceiveMail("PierreStocklist");
                HashSet<string> syncKeys = new HashSet<string>();
                foreach (ShopItemData itemData in shop.Items)
                {
                    if (!syncKeys.Add(itemData.Id))
                    {
                        Debug.Monitor.Log($"Shop {shopId} has multiple items with entry ID '{itemData.Id}'. This may cause unintended behavior.", LogLevel.Warn);
                    }
                    if (!ShopBuilder.CheckItemCondition(itemData.Condition, applyPierreStockList, out var isItemOutOfSeason))
                    {
                        continue;
                    }
                    IList<ItemQueryResult> list = ItemQueryResolver.TryResolve(itemData, itemQueryContext, ItemQuerySearchMode.All, itemData.AvoidRepeat, itemData.AvoidRepeat ? stockedItemIds : null, null, delegate (string query, string message)
                    {
                        Debug.Monitor.Log($"Failed parsing shop item query '{query}' for the '{shopId}' shop: {message}.", LogLevel.Warn);
                    });
                    int i = 0;
                    foreach (ItemQueryResult shopItem in list)
                    {
                        ISalable item = shopItem.Item;
                        item.Stack = shopItem.OverrideStackSize ?? item.Stack;
                        float price = ShopBuilder.GetBasePrice(shopItem, shop, itemData, item, isItemOutOfSeason, itemData.UseObjectDataPrice);
                        int availableStock = shopItem.OverrideShopAvailableStock ?? itemData.AvailableStock;
                        LimitedStockMode availableStockLimit = itemData.AvailableStockLimit;
                        string tradeItemId = shopItem.OverrideTradeItemId ?? itemData.TradeItemId;
                        int? tradeItemAmount = ((shopItem.OverrideTradeItemAmount > 0) ? shopItem.OverrideTradeItemAmount : new int?(itemData.TradeItemAmount));
                        if (tradeItemId == null || tradeItemAmount < 0)
                        {
                            tradeItemId = null;
                            tradeItemAmount = null;
                        }
                        if (itemData.IsRecipe)
                        {
                            item.Stack = 1;
                            availableStockLimit = LimitedStockMode.None;
                            availableStock = 1;
                        }
                        if (!itemData.IgnoreShopPriceModifiers)
                        {
                            price = Utility.ApplyQuantityModifiers(price, shop.PriceModifiers, shop.PriceModifierMode, null, null, item as Item, null, shopRandom);
                        }
                        price = Utility.ApplyQuantityModifiers(price, itemData.PriceModifiers, itemData.PriceModifierMode, null, null, item as Item, null, shopRandom);
                        if (!itemData.IsRecipe)
                        {
                            availableStock = (int)Utility.ApplyQuantityModifiers(availableStock, itemData.AvailableStockModifiers, itemData.AvailableStockModifierMode, null, null, item as Item, null, shopRandom);
                        }
                        if (!ShopBuilder.TrackSeenItems(stockedItemIds, item) || !itemData.AvoidRepeat)
                        {
                            if (availableStock < 0)
                            {
                                availableStock = int.MaxValue;
                            }
                            string syncKey = itemData.Id;
                            if (++i > 1)
                            {
                                syncKey += i;
                            }
                            int price2 = (int)price;
                            int stock2 = availableStock;
                            string tradeItem = tradeItemId;
                            int? tradeItemCount = tradeItemAmount;
                            LimitedStockMode stockMode = availableStockLimit;
                            string syncedKey = syncKey;
                            Item syncStacksWith = shopItem.SyncStacksWith;
                            List<string> actionsOnPurchase = itemData.ActionsOnPurchase;
                            stock.Add(item, new ItemStockInformation(price2, stock2, tradeItem, tradeItemCount, stockMode, syncedKey, syncStacksWith, null, actionsOnPurchase));
                        }
                    }
                }
            }
            Game1.player.team.synchronizedShopStock.UpdateLocalStockWithSyncedQuanitities(shopId, stock);
            return stock;
        }
    }
}