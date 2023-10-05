using System;
using System.Collections.Generic;
using StardewModdingAPI;
using OGJTransactions.Framework.Events;
using OGJTransactions.Framework.Trackers;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Static repository of <c>Tracker.Fired</c> events.
    /// </summary>
    public static class OGJTracker
    {
        public static event EventHandler<MoneyChangedEventArgs> MoneyChanged
        {
            add { moneyChangedTracker.Fired += value; }
            remove { moneyChangedTracker.Fired -= value; }
        }

        public static event EventHandler<PurchasedBuildingEventArgs> PurchasedBuilding
        {
            add { purchasedBuildingTracker.Fired += value; }
            remove { purchasedBuildingTracker.Fired -= value; }
        }

        public static event EventHandler<InventoryExchangedEventArgs> InventoryExchanged
        {
            add { inventoryExchangedTracker.Fired += value; }
            remove { inventoryExchangedTracker.Fired -= value; }
        }

        public static event EventHandler<PurchasedHouseUpgradeEventArgs> PurchasedHouseUpgrade
        {
            add { purchasedHouseUpgradeTracker.Fired += value; }
            remove { purchasedHouseUpgradeTracker.Fired -= value; }
        }

        public static event EventHandler<PurchasedToolUpgradeEventArgs> PurchasedToolUpgrade
        {
            add { purchasedToolUpgradeTracker.Fired += value; }
            remove { purchasedToolUpgradeTracker.Fired -= value; }
        }

        public static event EventHandler<PurchasedFarmAnimalEventArgs> PurchasedFarmAnimal
        {
            add { purchasedFarmAnimalTracker.Fired += value; }
            remove { purchasedFarmAnimalTracker.Fired -= value; }
        }

        public static event EventHandler<SoldShippingBinItemsEventArgs> SoldShippingBinItems
        {
            add { soldShippingBinItemsTracker.Fired += value; }
            remove { soldShippingBinItemsTracker.Fired -= value; }
        }

        private static MoneyChangedTracker moneyChangedTracker;
        private static PurchasedBuildingTracker purchasedBuildingTracker;
        private static InventoryExchangedTracker inventoryExchangedTracker;
        private static PurchasedHouseUpgradeTracker purchasedHouseUpgradeTracker;
        private static PurchasedToolUpgradeTracker purchasedToolUpgradeTracker;
        private static PurchasedFarmAnimalTracker purchasedFarmAnimalTracker;
        private static SoldShippingBinItemsTracker soldShippingBinItemsTracker;

        internal static void Initialize(IModHelper Helper, IMonitor Monitor)
        {
            moneyChangedTracker = new MoneyChangedTracker(Helper, Monitor);
            purchasedBuildingTracker = new PurchasedBuildingTracker(Helper, Monitor, moneyChangedTracker);
            inventoryExchangedTracker = new InventoryExchangedTracker(Helper, Monitor, moneyChangedTracker);
            purchasedHouseUpgradeTracker = new PurchasedHouseUpgradeTracker(Helper, Monitor, moneyChangedTracker);
            purchasedToolUpgradeTracker = new PurchasedToolUpgradeTracker(Helper, Monitor, moneyChangedTracker);
            purchasedFarmAnimalTracker = new PurchasedFarmAnimalTracker(Helper, Monitor, moneyChangedTracker);
            soldShippingBinItemsTracker = new SoldShippingBinItemsTracker(Helper, Monitor, moneyChangedTracker);
        }
    }

    // (*) (-) MoneyChangedTracker
    // (*) (-) InventoryExchangedTracker
    // (*) (-) PurchasedBuilingTracker
    // (*) (-) PurchasedHouseUpgradeTracker
    // (*) (-) PurchasedToolUpgradeTracker
    // (*) (-) PurchasedFarmAnimalTracker
    // (*) (-) SoldShippingBinItemsTracker
    // (-) (-) SplitFundsTracker
    // (-) (-) PurchasedShopItemTracker
    //      L  shop menu onPurchase
    //      G? detect when shop stock changes at same time as transaction.
}
