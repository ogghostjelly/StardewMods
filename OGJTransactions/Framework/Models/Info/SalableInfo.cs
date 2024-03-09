using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models
{
    public class SalableInfo
    {
        public readonly string Name;
        public readonly string DisplayName;
        public readonly int Stack;
        public readonly string Description;

        [JsonConstructor]
        public SalableInfo(string name, string displayName, int stack, string description)
        {
            this.Name = name;
            this.DisplayName = displayName;
            this.Stack = stack;
            this.Description = description;
        }

        public SalableInfo(ISalable salable)
            : this(salable.Name, salable.DisplayName, salable.Stack, salable.getDescription())
        {
        }
    }
}
