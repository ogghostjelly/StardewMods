namespace OGJTransactions.Framework.Models.Info
{
    public class HouseUpgradeInfo
    {
        public int OldLevel;
        public int NewLevel;

        public HouseUpgradeInfo()
        {
        }

        public HouseUpgradeInfo(int oldLevel, int newLevel)
        {
            this.OldLevel = oldLevel;
            this.NewLevel = newLevel;
        }

    }
}
