using System.Collections.Generic;
using System.Linq;
using StardewValley;
using StardewValley.Internal;
using StardewValley.GameData.Shops;
using StardewModdingAPI;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework.Events;
using System;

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

        private static readonly Dictionary<string, List<string>> locationToShops = new Dictionary<string, List<string>>()
        {
            ["SeedShop"] = new List<string> { "SeedShop" },
            ["AdventureGuild"] = new List<string> { "AdventureShop", "AdventureGuildRecovery" },
            ["AnimalShop"] = new List<string> { "AnimalShop", "PetAdoption" },
            ["Blacksmith"] = new List<string> { "Blacksmith", "ClintUpgrade" },
            ["Forest"] = new List<string> { "Traveler", "HatMouse" },
        };

        /*
        TODO finish setting all the locations
        
        private static readonly Dictionary<string, string[]> shopToLocations = new Dictionary<string, string[]>()
        {
            ["BoxOffice"] = new string[] { },
            ["Carpenter"] = new string[] { },
            ["Casino"] = new string[] { },
            ["Concessions"] = new string[] { },
            ["DesertFestival_Abigail"] = new string[] { },
            ["DesertFestival_Maru"] = new string[] { },
            ["DesertFestival_Emily"] = new string[] { },
            ["DesertFestival_Leah"] = new string[] { },
            ["DesertFestival_Harvey"] = new string[] { },
            ["DesertFestival_Pierre"] = new string[] { },
            ["DesertFestival_Sam"] = new string[] { },
            ["DesertFestival_Sebastian"] = new string[] { },
            ["DesertFestival_Alex"] = new string[] { },
            ["DesertFestival_Caroline"] = new string[] { },
            ["DesertFestival_Gus"] = new string[] { },
            ["DesertFestival_Elliott"] = new string[] { },
            ["DesertFestival_Haley"] = new string[] { },
            ["DesertFestival_Demetrius"] = new string[] { },
            ["DesertFestival_Clint"] = new string[] { },
            ["DesertFestival_Robin"] = new string[] { },
            ["DesertFestival_Pam"] = new string[] { },
            ["DesertFestival_Penny"] = new string[] { },
            ["DesertFestival_Leo"] = new string[] { },
            ["DesertFestival_Evelyn"] = new string[] { },
            ["DesertFestival_George"] = new string[] { },
            ["DesertFestival_Marnie"] = new string[] { },
            ["DesertFestival_Shane"] = new string[] { },
            ["DesertFestival_Jas"] = new string[] { },
            ["DesertFestival_Jodi"] = new string[] { },
            ["DesertFestival_Vincent"] = new string[] { },
            ["DesertFestival_Kent"] = new string[] { },
            ["DesertFestival_EggShop"] = new string[] { },
            ["DesertTrade"] = new string[] { },
            ["Dwarf"] = new string[] { },
            ["Festival_DanceOfTheMoonlightJellies_Pierre"] = new string[] { },
            ["Festival_EggFestival_Pierre"] = new string[] { },
            ["Festival_FeastOfTheWinterStar_Pierre"] = new string[] { },
            ["Festival_FestivalOfIce_TravelingMerchant"] = new string[] { },
            ["Festival_FlowerDance_Pierre"] = new string[] { },
            ["Festival_Luau_Pierre"] = new string[] { },
            ["Festival_NightMarket_DecorationBoat"] = new string[] { },
            ["Festival_NightMarket_MagicBoat_Day1"] = new string[] { },
            ["Festival_NightMarket_MagicBoat_Day2"] = new string[] { },
            ["Festival_NightMarket_MagicBoat_Day3"] = new string[] { },
            ["Festival_SpiritsEve_Pierre"] = new string[] { },
            ["Festival_StardewValleyFair_StarTokens"] = new string[] { },
            ["FishShop"] = new string[] { },
            ["Furniture Catalogue"] = new string[] { },
            ["Hospital"] = new string[] { },
            ["IceCreamStand"] = new string[] { },
            ["IslandTrade"] = new string[] { },
            ["Joja"] = new string[] { },
            ["QiGemShop"] = new string[] { },
            ["ResortBar"] = new string[] { },
            ["Saloon"] = new string[] { },
            ["Sandy"] = new string[] { },
            ["Bookseller"] = new string[] { },
            ["ShadowShop"] = new string[] { },
            ["VolcanoShop"] = new string[] { },
            ["Raccoon"] = new string[] { },
            ["JojaFurnitureCatalogue"] = new string[] { },
            ["WizardFurnitureCatalogue"] = new string[] { },
            ["JunimoFurnitureCatalogue"] = new string[] { },
            ["BooksellerTrade"] = new string[] { },
            ["RetroFurnitureCatalogue"] = new string[] { },
            ["TrashFurnitureCatalogue"] = new string[] { },

            ["Catalogue"] = new string[] { },
    };
            */
        
        public static IEnumerable<string> GetShopsInLocation(string locationId)
        {
            if (!locationToShops.ContainsKey(locationId))
            {
                return Enumerable.Empty<string>();
            }

            return locationToShops[locationId];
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
                ItemQueryContext itemQueryContext = new ItemQueryContext(location, player, shopRandom);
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