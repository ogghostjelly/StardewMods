using System.Collections.Generic;
using StardewModdingAPI;
using StardewValley;
using OGJTransactions.Framework.Trackers;
using OGJTransactions.Framework.Events;

namespace OGJTransactions.Framework
{
    /// <summary>
    /// Just prints stuff to console to make debugging easier.
    /// </summary>
    internal class DebugPrinter
    {
        protected IModHelper Helper;
        protected IMonitor Monitor;

        public DebugPrinter(ModEntry mod)
        {
            this.Helper = mod.Helper;
            this.Monitor = mod.Monitor;

            mod.moneyChangedTracker.Fired += OnMoneyChanged;
            mod.inventoryModifiedTracker.Fired += OnInventoryModified;
            mod.buildingPurchasedTracker.Fired += OnBuildingPurchased;
            mod.houseUpgradePurchasedTracker.Fired += OnHouseUpgradePurchased;
            mod.toolUpgradePurchasedTracker.Fired += OnToolUpgradePurchased;
            mod.farmAnimalPurchasedTracker.Fired += OnFarmAnimalPurchased;
            mod.shippingBinItemsSoldTracker.Fired += OnShippingBinItemsSold;
            mod.inventoryExchangeTracker.Fired += OnInventoryExchange;
        }

        private void OnMoneyChanged(object sender, MoneyChangedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks} {args.BeforeMoney} -> {args.AfterMoney}");
        }

        private void OnInventoryModified(object sender, InventoryModifiedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks} {InventoryModifiedEventArgsToString(args)}");
        }

        private void OnInventoryExchange(object sender, InventoryExchangeEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks} {InventoryModificationsToString(args.InventoryModifications)}");
        }

        private void OnShippingBinItemsSold(object sender, ShippingBinItemsSoldEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks} {ShippedItemsToString(args.ShippedItems)}");
        }

        private void OnHouseUpgradePurchased(object sender, HouseUpgradePurchasedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks}");
        }

        private void OnToolUpgradePurchased(object sender, ToolUpgradePurchasedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks}");
        }

        private void OnBuildingPurchased(object sender, BuildingPurchasedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks}");
        }

        private void OnFarmAnimalPurchased(object sender, FarmAnimalPurchasedEventArgs args)
        {
            Monitor.Log($"{args.Player.displayName} | {GetMethodName()} {Game1.ticks} {args.PurchasedAnimal.displayType}");
        }

        private string InventoryModificationsToString(IEnumerable<InventoryModifiedEventArgs> args)
        {
            if (args is null)
                return "null";

            var stringBuilder = new System.Text.StringBuilder();

            foreach (var v in args)
            {
                stringBuilder.Append(", { ");
                stringBuilder.Append(InventoryModifiedEventArgsToString(v));
                stringBuilder.Append(" }");
            }

            stringBuilder.Remove(0, 2);
            stringBuilder.Insert(0, "[");
            stringBuilder.Append("]");

            return stringBuilder.ToString();
        }

        private string InventoryModifiedEventArgsToString(InventoryModifiedEventArgs args)
        {
            if (args.QuantityChanged)
                return $"{ItemToString(args.NewItem)} {args.OldStack} -> {args.NewStack}";
            else
                return $"{ItemToString(args.OldItem)} -> {ItemToString(args.NewItem)}";
        }

        private string ShippedItemsToString(IEnumerable<Item> items)
        {
            if (items is null)
                return "null";

            var stringBuilder = new System.Text.StringBuilder();

            foreach (var v in items)
            {
                stringBuilder.Append(", ");
                stringBuilder.Append($"{ItemToString(v)} x{v.Stack}");
            }

            if (stringBuilder.Length >= 2) stringBuilder.Remove(0, 2);
            stringBuilder.Insert(0, "[");
            stringBuilder.Append("]");

            return stringBuilder.ToString();
        }

        private static string ItemToString(Item item)
        {
            return item != null ? item.DisplayName.Replace(' ', '-') : "null";
        }

        private static string GetMethodName([System.Runtime.CompilerServices.CallerMemberName] string memberName = "")
        {
            return memberName;
        }
    }
}
