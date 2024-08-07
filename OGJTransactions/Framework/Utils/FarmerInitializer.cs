using System.Diagnostics;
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
        public delegate void Action(Farmer farmer);
        private static readonly List<Action> actions = new List<Action>();
        private static readonly HashSet<Farmer> hasSubscribed = new HashSet<Farmer>();

        static FarmerInitializer()
        {
            Main.mod.Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private static void OnUpdateTicked(object sender, UpdateTickedEventArgs args)
        {
            if (!Context.IsWorldReady)
                return;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (hasSubscribed.Contains(farmer))
                    continue;

                foreach (Action action in actions)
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
        public static void Connect(Action action)
        {
            foreach (Farmer farmer in hasSubscribed)
            {
                action(farmer);
            }

            actions.Add(action);
        }
    }
}