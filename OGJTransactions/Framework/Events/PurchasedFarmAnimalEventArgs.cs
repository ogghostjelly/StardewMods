using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using OGJTransactions.Framework.Events;


namespace OGJTransactions.Framework.Events
{
    public class PurchasedFarmAnimalEventArgs : MoneyChangedEventArgs
    {
        public readonly FarmAnimal PurchasedAnimal;

        public PurchasedFarmAnimalEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, FarmAnimal PurchasedAnimal)
            : base(Player, AfterMoney, BeforeMoney)
        {
            this.PurchasedAnimal = PurchasedAnimal;
        }
    }
}
