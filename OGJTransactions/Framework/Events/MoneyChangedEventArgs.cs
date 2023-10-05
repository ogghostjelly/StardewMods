using StardewValley;


namespace OGJTransactions.Framework.Events
{
    /// <summary>
    /// Money changed event arguments.
    /// </summary>
    public class MoneyChangedEventArgs
    {
        /// <summary>
        /// The player who's money changed.
        /// </summary>
        public readonly Farmer Player;
        /// <summary>
        /// How much money the player had after it changed.
        /// </summary>
        public readonly int AfterMoney;
        /// <summary>
        /// How much money the player had before it changed.
        /// </summary>
        public readonly int BeforeMoney;

        public MoneyChangedEventArgs(Farmer Player, int AfterMoney, int BeforeMoney)
        {
            this.Player = Player;
            this.AfterMoney = AfterMoney;
            this.BeforeMoney = BeforeMoney;
        }
    }
}
