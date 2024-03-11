using System;
using System.Text;
using Newtonsoft.Json;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class LocationInfo
    {
        public readonly string Name;

        [JsonConstructor]
        public LocationInfo(string name)
        {
            this.Name = name;
        }

        public string GetDisplayName()
        {
            var builder = new StringBuilder();

            foreach (var ch in this.Name)
            {
                if (Char.IsUpper(ch))
                {
                    builder.Append(' ').Append(ch);
                }
                else
                {
                    builder.Append(ch);
                }
            }

            return builder.ToString().Trim();
        }

        public LocationInfo(GameLocation location)
            : this(location.Name)
        {
        }
    }
}
