using System;
using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class SalableInfo
    {
        public readonly string Name;
        public readonly string DisplayName;

        [JsonConstructor]
        public SalableInfo(string name, string displayName)
        {
            this.Name = name;
            this.DisplayName = displayName;
        }

        public SalableInfo(ISalable salable)
            : this(salable.Name, salable.DisplayName)
        {
        }
    }
}
