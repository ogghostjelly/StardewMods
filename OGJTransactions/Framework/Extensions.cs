using System;
using System.Collections.Generic;
using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;


namespace OGJTransactions.Framework
{
    internal static class DictionaryExtensions
    {
        public static TValue TryGet<TKey, TValue>(this IDictionary<TKey, TValue> dict, TKey key, TValue defaultValue = default(TValue))
        {
            if (dict.ContainsKey(key))
                return dict[key];

            return defaultValue;
        }
    }

    internal static class FarmerInitializer
    {
        private static readonly List<Action<Farmer>> actions = new List<Action<Farmer>>();
        private static readonly HashSet<Farmer> hasSubscribed = new HashSet<Farmer>();
        private static bool hasInitialized = false;

        private static void EnsureInitialized(IModHelper Helper)
        {
            if (hasInitialized)
                return;

            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;

            hasInitialized = true;
        }

        private static void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (hasSubscribed.Contains(farmer))
                    continue;

                foreach (Action<Farmer> action in actions)
                {
                    action(farmer);
                }

                hasSubscribed.Add(farmer);
            }
        }

        /// <summary>
        /// Calls <paramref>action</paramref> once for every farmer.
        /// Including when they join the game.
        /// </summary>
        /// <param name="Helper">Helper.</param>
        /// <param name="action">Action.</param>
        public static void ConnectFarmerInitialize(this IModHelper Helper, Action<Farmer> action)
        {
            EnsureInitialized(Helper);

            foreach (Farmer farmer in hasSubscribed)
            {
                action(farmer);
            }

            actions.Add(action);
        }
    }
}
