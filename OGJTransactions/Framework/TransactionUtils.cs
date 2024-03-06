using System.Collections.Generic;
using Newtonsoft.Json;
using OGJTransactions.Framework.Models;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework
{
    internal static class TransactionUtils
    {
        private static IModHelper Helper;
        private static IMonitor Monitor;

        internal static void Initialize(IModHelper helper, IMonitor monitor)
        {
            Helper = helper;
            Monitor = monitor;
        }

        /// <summary>Where in modData the data is stored.</summary>
        public const string DATA_KEY = "money-history-data";
    
        public static void AddTransaction(Farmer player, Transaction value)
        {
            var data = GetTransactions(player);
            data.Add(value);
            SetTransactions(player, data);
        }
    
        /// <summary>Gets the data history.</summary>
        /// <returns>The data.</returns>
        public static List<Transaction> GetTransactions(Farmer player)
        {
            if (!player.modData.ContainsKey(DATA_KEY))
            {
                return new List<Transaction>();
            }
            
            return JsonConvert.DeserializeObject<List<Transaction>>(player.modData[DATA_KEY]);
        }
        
        public static void SetTransactions(Farmer player, List<Transaction> data)
        {
            player.modData[DATA_KEY] = JsonConvert.SerializeObject(data);
        }
    }
}
