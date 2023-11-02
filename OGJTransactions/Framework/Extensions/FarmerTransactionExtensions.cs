using System.Collections.Generic;
using StardewValley;
using OGJTransactions.Framework.Models;
using Newtonsoft.Json;
using StardewModdingAPI;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Extensions in StardewValley.Farmer for manipulating transaction history.
    /// </summary>
    static class TransactionFarmerExtensions
    {
        /// <summary>
        /// Where in modData the transaction history is stored.
        /// </summary>
        public static string dataKey = $"money-history-data";


        /// <summary>
        /// If the farmer does not have transaction history then give it an empty one.
        /// </summary>
        public static void ValidateTransactions(this Farmer farmer)
        {
            if (!Game1.player.modData.ContainsKey(dataKey))
            {
                farmer.SetTransactions(new List<Transaction>());
            }
        }

        /// <summary>
        /// Adds the transaction.
        /// </summary>
        /// <param name="transaction">Transaction.</param>
        public static void AddTransaction(this Farmer farmer, Transaction transaction)
        {
            var transactions = farmer.GetTransactions();
            transactions.Add(transaction);
            farmer.SetTransactions(transactions);
        }

        /// <summary>
        /// Clears the transactions.
        /// </summary>
        public static void ClearTransactions(this Farmer farmer)
        {
            var transactions = farmer.GetTransactions();
            transactions.Clear();
            farmer.SetTransactions(transactions);
        }

        /// <summary>
        /// Gets the transaction history.
        /// </summary>
        /// <returns>The transactions.</returns>
        public static List<Transaction> GetTransactions(this Farmer farmer)
        {
            farmer.ValidateTransactions();
            return JsonConvert.DeserializeObject<List<Transaction>>(farmer.modData[dataKey]);
        }

        /// <summary>
        /// Sets the transaction history.
        /// </summary>
        /// <param name="transactions">Transactions.</param>
        public static void SetTransactions(this Farmer farmer, List<Transaction> transactions)
        {
            farmer.modData[dataKey] = JsonConvert.SerializeObject(transactions);
        }

        /// <summary>
        /// Adds a note to the last transaction.
        /// </summary>
        /// <param name="farmer">Farmer.</param>
        /// <param name="note">Note.</param>
        public static void AddNoteToLastTransaction(this Farmer farmer, string note)
        {
            var transactions = farmer.GetTransactions();
            transactions[transactions.Count - 1].notes.Add(note);
            farmer.SetTransactions(transactions);
        }
    }
}