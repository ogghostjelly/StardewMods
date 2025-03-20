using System;
using System.Collections.Generic;
using System.Linq;
using OGJTransactions.Framework.LegacyModels.Info;

namespace OGJTransactions.Framework.LegacyModels
{
    /// <summary>
    /// An exchange of monetary goods.
    /// </summary>
    [Obsolete("Outdated legacy data structure use OGJTransactions.Framework.Models.Transaction instead.")]
    public class LegacyTransaction
    {
        public Models.SDateTime Time;
        public int OldMoney;
        public int NewMoney;
        public List<Models.Info.HouseUpgradeInfo> UpgradedHouses = new List<Models.Info.HouseUpgradeInfo>();
        public List<Models.Info.FarmAnimalInfo> SoldFarmAnimals = new List<Models.Info.FarmAnimalInfo>();
        public List<Models.Info.FarmAnimalInfo> BoughtFarmAnimals = new List<Models.Info.FarmAnimalInfo>();
        public List<Models.Info.InventoryItemInfo> InventoryInfo = new List<Models.Info.InventoryItemInfo>();
        public List<Models.Info.ToolUpgradeInfo> UpgradedTools = new List<Models.Info.ToolUpgradeInfo>();
        public List<Models.Info.ShippingBinItemInfo> SoldShippingBinItems = new List<Models.Info.ShippingBinItemInfo>();
        public List<Models.Info.BuildingInfo> BoughtBuildings = new List<Models.Info.BuildingInfo>();
        public List<Models.Info.BuildingInfo> SoldBuildings = new List<Models.Info.BuildingInfo>();
        public List<Models.Info.QuestInfo> ClaimedQuests = new List<Models.Info.QuestInfo>();
        public List<Models.Info.ShopStockChangeInfo> ShopPurchases = new List<Models.Info.ShopStockChangeInfo>();
        public List<ShopStockInfo> ShopStockInLocation = new List<ShopStockInfo>();
        public Models.Info.LocationInfo Location;

        public LegacyTransaction()
        {
        }

        public Models.Transaction Migrate()
        {
            var shopStockInLocation = new Dictionary<string, List<Models.Info.ShopStockInfo>>();

            foreach (var value in this.ShopStockInLocation)
            {
                if (!shopStockInLocation.ContainsKey(value.ShopName))
                {
                    shopStockInLocation[value.ShopName] = new List<Models.Info.ShopStockInfo>();
                }

                shopStockInLocation[value.ShopName].Add(value.Migrate());
            }

            return new Models.Transaction
            {
                Time = this.Time,
                OldMoney = this.OldMoney,
                NewMoney = this.NewMoney,
                UpgradedHouses = this.UpgradedHouses,
                SoldFarmAnimals = this.SoldFarmAnimals,
                BoughtFarmAnimals = this.BoughtFarmAnimals,
                InventoryInfo = this.InventoryInfo,
                UpgradedTools = this.UpgradedTools,
                SoldShippingBinItems = this.SoldShippingBinItems,
                BoughtBuildings = this.BoughtBuildings,
                SoldBuildings = this.SoldBuildings,
                ClaimedQuests = this.ClaimedQuests,
                ShopPurchases = this.ShopPurchases,
                ShopStockInLocation = shopStockInLocation,
                Location = this.Location,
            };
        }
    }
}
