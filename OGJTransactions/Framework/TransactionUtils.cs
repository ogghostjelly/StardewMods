using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using OGJTransactions.Framework.LegacyModels;
using OGJTransactions.Framework.Models;
using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework
{
    internal static class TransactionUtils
    {
        private static string uniqueId;
        private static IModHelper Helper;
        private static IMonitor Monitor;

        public const int VersionNumber = 1;
        public static string VersionKey => $"{uniqueId}/Version";
        public static string DataKey => $"{uniqueId}/Transactions";

        internal static void Initialize(string p_uniqueId, IModHelper helper, IMonitor monitor)
        {
            uniqueId = p_uniqueId;
            Helper = helper;
            Monitor = monitor;
        }
        
        public static void AddTransaction(Farmer player, Transaction value)
        {
            var data = GetTransactions(player);
            data.Add(value);
            SetTransactions(player, data);
        }
        
        public static List<Transaction> GetTransactions(Farmer player)
        {
            ApplyDataFixes(player);

            if (!player.modData.ContainsKey(DataKey))
            {
                return new List<Transaction>();
            }

            return JsonConvert.DeserializeObject<List<Transaction>>(player.modData[DataKey]);
        }
        
        public static void SetTransactions(Farmer player, List<Transaction> data)
        {
            player.modData[DataKey] = JsonConvert.SerializeObject(data);
            UpdateStoredVersion(player);
        }

        public static void ApplyDataFixes(Farmer player)
        {
            const string OLD_DATA_KEY = "money-history-data";
            if (player.modData.ContainsKey(OLD_DATA_KEY))
            {
                Monitor.Log($"Detected legacy data format, migrating to newer format!");
                
                Monitor.Log("OLD DATA");
                Monitor.Log(player.modData[OLD_DATA_KEY]);

                #pragma warning disable CS0612 // Type or member is obsolete
                var legacyData = JsonConvert.DeserializeObject<List<LegacyTransaction>>(player.modData[OLD_DATA_KEY]);
                #pragma warning restore CS0612 // Type or member is obsolete

                var data = new List<Transaction>();

                foreach (var legacyTransaction in legacyData)
                {
                    data.Add(legacyTransaction.Migrate());
                }

                player.modData[DataKey] = JsonConvert.SerializeObject(data);
                Monitor.Log("NEW DATA");
                Monitor.Log(player.modData[DataKey]);

                player.modData.Remove(OLD_DATA_KEY);
            }

            UpdateStoredVersion(player);
        }

        public static void UpdateStoredVersion(Farmer player)
        {
            player.modData[VersionKey] = VersionNumber.ToString();
        }
    }
}
