using System.Collections.Generic;
using Newtonsoft.Json;
using StardewModdingAPI;
using StardewValley;


namespace OGJTransactions.Framework.Models
{

    public class StockInfo
    {
        public readonly List<(SalableInfo, int, int)> Stock = new List<(SalableInfo, int, int)>();

        [JsonConstructor]
        public StockInfo(List<(SalableInfo, int, int)> stock)
        {
            // todo debug please delete this for loop it was only for debugging
            for (var i = 0; i < stock.Count; i++)
            {
                if (stock[i].Item3 == 0)
                {
                    stock[i] = (stock[i].Item1, stock[i].Item2, int.MaxValue);
                }
            }

            this.Stock = stock;
        }

        public StockInfo(IModHelper helper, Farmer player, GameLocation location)
        {
            foreach (var stock in ShopHistory.GetPreviousCachedShops(location.Name, player))
            {
                foreach (var kvp in stock)
                {
                    this.Stock.Add((new SalableInfo(kvp.Key), kvp.Value[0], kvp.Value[1]));
                }
            }

        }
    }
}
