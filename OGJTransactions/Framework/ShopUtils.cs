using System.Collections.Generic;
using System.Linq;

namespace OGJTransactions.Framework
{
    public static class ShopUtils
    {
        private static readonly Dictionary<string, List<string>> locationToShops = new Dictionary<string, List<string>>();

        static ShopUtils()
        {
            foreach (var kvp in shopToLocations)
            {
                foreach (var location in kvp.Value)
                {
                    if (!locationToShops.ContainsKey(location))
                    {
                        locationToShops.Add(location, new List<string>());
                    }

                    locationToShops[location].Add(kvp.Key);
                }
            }
        }

        private static readonly Dictionary<string, string[]> shopToLocations = new Dictionary<string, string[]>()
        {
            ["AdventureGuildRecovery"] = new string[] { "AdventureGuild" },
            ["AdventureShop"] = new string[] { "AdventureGuild" },
            ["AnimalShop"] = new string[] { "AnimalShop" },
            ["PetAdoption"] = new string[] { "AnimalShop" },
            ["Blacksmith"] = new string[] { "Blacksmith" },
            ["ClintUpgrade"] = new string[] { "Blacksmith" },
            /*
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
            ["HatMouse"] = new string[] { },
            ["Hospital"] = new string[] { },
            ["IceCreamStand"] = new string[] { },
            ["IslandTrade"] = new string[] { },
            ["Joja"] = new string[] { },
            ["QiGemShop"] = new string[] { },
            ["ResortBar"] = new string[] { },
            ["Saloon"] = new string[] { },
            ["Sandy"] = new string[] { },
            ["SeedShop"] = new string[] { },
            ["Bookseller"] = new string[] { },
            ["ShadowShop"] = new string[] { },
            ["Traveler"] = new string[] { },
            ["VolcanoShop"] = new string[] { },
            ["Raccoon"] = new string[] { },
            ["JojaFurnitureCatalogue"] = new string[] { },
            ["WizardFurnitureCatalogue"] = new string[] { },
            ["JunimoFurnitureCatalogue"] = new string[] { },
            ["BooksellerTrade"] = new string[] { },
            ["RetroFurnitureCatalogue"] = new string[] { },
            ["TrashFurnitureCatalogue"] = new string[] { },

            ["Catalogue"] = new string[] { },
            */
        };

        public static IEnumerable<string> GetShopsInLocation(string locationId)
        {
            if (!locationToShops.ContainsKey(locationId))
            {
                return Enumerable.Empty<string>();
            }

            return locationToShops[locationId];
        }

        public static IEnumerable<string> GetLocationsOfShop(string shopId)
        {
            if (!shopToLocations.ContainsKey(shopId))
            {
                return Enumerable.Empty<string>();
            }

            return shopToLocations[shopId];
        }
    }
}