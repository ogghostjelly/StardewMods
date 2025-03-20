using System;
using System.Collections.Generic;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Utils
{
    /// <summary>
    /// Utility class for calling actions on farmers.
    /// Every action will be called exactly once for every online farmer.
    /// </summary>
    public static class FarmerInitializer
    {
        private static readonly List<Action<Farmer>> actions = new List<Action<Farmer>>();
        private static readonly HashSet<Farmer> hasSubscribed = new HashSet<Farmer>();
        private static bool hasInitialized = false;

        internal static void Initialize(IModHelper Helper)
        {
            if (hasInitialized)
                return;

            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;

            hasInitialized = true;
        }

        private static void OnUpdateTicked(object? sender, UpdateTickedEventArgs args)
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
        /// <param name="action">Action.</param>
        public static void Connect(Action<Farmer> action)
        {
            foreach (Farmer farmer in hasSubscribed)
            {
                action(farmer);
            }

            actions.Add(action);
        }
    }
}
