using System.Collections.Generic;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Key value pair extensions.
    /// </summary>
    internal static class KeyValuePairExtensions
    {
        /// <summary>
        /// Deconstruct the specified keyValuePair, key and value.
        /// </summary>
        /// <param name="keyValuePair">Key value pair.</param>
        /// <param name="key">Key.</param>
        /// <param name="value">Value.</param>
        /// <typeparam name="TKey">The 1st type parameter.</typeparam>
        /// <typeparam name="TValue">The 2nd type parameter.</typeparam>
        public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair, out TKey key, out TValue value)
        {
            key = keyValuePair.Key;
            value = keyValuePair.Value;
        }
    }
}