using System;
using System.Text;
using StardewValley;

namespace OGJTransactions.Framework.Models.Info
{
    public class LocationInfo
    {
        public string Name;

        public LocationInfo()
        {
        }

        public LocationInfo(GameLocation location)
        {
            this.Name = location.Name;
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
    }
}
