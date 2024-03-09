namespace OGJTransactions.Framework.Models
{
    public class HouseUpgradeInfo
    {
        public readonly int OldLevel;
        public readonly int NewLevel;

        public HouseUpgradeInfo(int oldLevel, int newLevel)
        {
            this.OldLevel = oldLevel;
            this.NewLevel = newLevel;
        }
    }
}
