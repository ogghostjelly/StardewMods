using System;
using StardewValley;
using System.Collections.Generic;
using System.Text;
using OGJTransactions.Framework.Tracker;
using OGJTransactions.Framework.Models;
namespace OGJTransactions.Framework.Utils
{
    public static class DebugString
    {
        public static string ToDebugString(this object obj)
        {
            if (obj is string str)
            {
                return str.ToDebugString();
            }
            if (obj is Farmer farmer)
            {
                return farmer.ToDebugString();
            }
            if (obj is Item item)
            {
                return item.ToDebugString();
            }
            if (obj is IEnumerable<object> e)
            {
                return e.ToDebugString();
            }
            if (obj is InventoryChangeData change)
            {
                return change.ToDebugString();
            }

            return (obj?.ToString()).ToDebugString();
        }

        public static string ToDebugString(this string str)
        {
            return str ?? "null";
        }

        public static string ToDebugString(this Farmer farmer)
        {
            return farmer?.displayName ?? "Noone";
        }

        public static string ToDebugString(this Item item)
        {
            return (item != null ? $"{item.DisplayName}*{item.Stack}" : null).ToDebugString();
        }

        public static string ToDebugString(this InventoryChangeData change)
        {
            if (change.QuantityChanged) {
                return $"for {change.NewItem?.DisplayName ?? "null"} at {change.Index} from {change.OldStack.ToDebugString()} to {change.NewStack.ToDebugString()}";
            }
            else
            {
                return $"at {change.Index} from {change.OldItem?.ToDebugString() ?? "null"} to {change.NewItem?.ToDebugString() ?? "null"}";
            }
        }

        public static string ToDebugString<T>(this IEnumerable<T> e)
        {
            var ret = new StringBuilder();

            ret.Append("[");

            foreach (var value in e)
            {
                ret.Append(value?.ToDebugString() ?? "null");
                ret.Append(", ");
            }

            if (ret.Length >= 3)
            {
                ret.Length -= 2;
            }

            ret.Append("]");

            return ret.ToString();
        }
    }
}
