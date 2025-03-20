using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class SalableInfo
    {
        public string? Name;
        public string? DisplayName;

        public SalableInfo()
        {
        }

        public SalableInfo(ISalable salable)
        {
            this.Name = salable.Name;
            this.DisplayName = salable.DisplayName;
        }
    }
}
