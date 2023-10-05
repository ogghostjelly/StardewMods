using System.Collections.Generic;


namespace OGJTransactions.Framework
{
    /// <summary>
    /// Key value pair extensions.
    /// </summary>
    internal static class KeyValuePairExtensions
    {
        public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> keyValuePair, out TKey key, out TValue value)
        {
            key = keyValuePair.Key;
            value = keyValuePair.Value;
        }
    }
}