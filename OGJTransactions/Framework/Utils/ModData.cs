using StardewValley;
using System.Collections.Generic;
using OGJTransactions.Framework.Models;
using System;
using System.Xml.Serialization;
using System.IO;

namespace OGJTransactions.Framework.Utils
{
    /// <summary>
    /// A utility for modifying `modData`.
    /// Has serialization and deserialization and better support for handling naming conflicts with other mods.
    /// </summary>
    public static class ModData
    {
        public static string UniqueId => Main.mod.ModManifest.UniqueID;

        public static string GetKey(string key)
        {
            return $"{UniqueId}/{key}";
        }

        public static void SetModData(this IHaveModData @object, string key, string value)
        {
            @object.modData[GetKey(key)] = value;
        }

        public static string GetModData(this IHaveModData @object, string key)
        {
            @object.modData.TryGetValue(GetKey(key), out string data);
            return data;
        }

        public static void SetModData<T>(this IHaveModData @object, string key, T value)
        {
            var writer = new StringWriter();
            var serializer = new XmlSerializer(typeof(T));
            serializer.Serialize(writer, value);
            string serializedValue = writer.ToString();
            @object.SetModData(key, serializedValue);
        }

        public static T GetModData<T>(this IHaveModData @object, string key)
        {
            string serializedValue = @object.GetModData(key);
            if (serializedValue == null)
            {
                return default;
            }
            TextReader reader = new StringReader(serializedValue);
            var serializer = new XmlSerializer(typeof(T));
            var value = (T)serializer.Deserialize(reader);
            return value;
        }
    }

    /// <summary>
    /// Handles reading and writing transaction data.
    /// </summary>
    public static class TransactionData
    {
        public const string TRANSACTION_KEY = "Transactions";

        public static void SetTransactions(this Farmer farmer, List<Transaction> value)
        {
            farmer.SetModData(TRANSACTION_KEY, value);
        }

        public static List<Transaction> GetTransactions(this Farmer farmer)
        {
            return farmer.GetModData<List<Transaction>>(TRANSACTION_KEY);
        }

        public static void ModifyTransactions(this Farmer farmer, Action<List<Transaction>> action)
        {
            var transactions = farmer.GetTransactions() ?? new List<Transaction>();
            action(transactions);
            farmer.SetTransactions(transactions);
        }

        public static void AddTransaction(this Farmer farmer, Transaction transaction)
        {
            farmer.ModifyTransactions((obj) =>
            {
                obj.Add(transaction);
            });
        }
    }
}
