using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Purchased farm animal event arguments.
    /// </summary>
    public class PurchasedFarmAnimalEventArgs : MoneyChangedEventArgs
    {
        /// <summary>
        /// The purchased animal.
        /// </summary>
        public readonly FarmAnimal PurchasedAnimal;

        public PurchasedFarmAnimalEventArgs(Farmer Player, int AfterMoney, int BeforeMoney, FarmAnimal PurchasedAnimal)
            : base(Player, AfterMoney, BeforeMoney)
        {
            this.PurchasedAnimal = PurchasedAnimal;
        }
    }
}
