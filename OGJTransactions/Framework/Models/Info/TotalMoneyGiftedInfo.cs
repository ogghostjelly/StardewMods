using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class TotalMoneyGiftedInfo
    {
        public uint OldMoney;
        public uint NewMoney;

        public TotalMoneyGiftedInfo()
        {
        }

        public TotalMoneyGiftedInfo(uint oldValue, uint newValue)
        {
            this.OldMoney = oldValue;
            this.NewMoney = newValue;
        }
    }
}
