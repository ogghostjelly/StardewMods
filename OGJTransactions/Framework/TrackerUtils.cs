using StardewModdingAPI;
using StardewValley;

namespace OGJTransactions.Framework
{
    /// <summary>
    /// Utilities for checking whether a <see cref="Farmer"/> should be tracked.
    /// 
    /// Designates a random player as the master tracker.
    /// Every player that has the mod installed will track themselves.
    /// Every player that doesn't have the mod installed will be tracked by the master tracker.
    /// </summary>
    internal static class TrackerUtils
    {
        private static bool hasSubscribed = false;
        private static Farmer? cachedMasterTracker;
        
        private static Farmer? GetMasterTracker(this IModHelper helper)
        {
            if (!hasSubscribed)
            {
                helper.Events.GameLoop.SaveLoaded += (sender, e) => UpdateMasterTracker(helper);
                helper.Events.Multiplayer.PeerConnected += (sender, e) => UpdateMasterTracker(helper);
                helper.Events.Multiplayer.PeerDisconnected += (sender, e) => UpdateMasterTracker(helper);
                UpdateMasterTracker(helper);
                hasSubscribed = true;
            }

            return cachedMasterTracker;
        }

        /// <summary>
        /// The master tracker is the player with the largest UniqueMultiplayerID that has the mod.
        /// Since the UMID is a random number, the master tracker will be selected randomly.
        /// </summary>
        /// <param name="helper">Helper.</param>
        private static void UpdateMasterTracker(IModHelper helper)
        {
            Farmer? masterTracker = null;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!HasThisMod(helper, farmer))
                    continue;

                if (masterTracker == null)
                    masterTracker = farmer;

                if (farmer.UniqueMultiplayerID > masterTracker.UniqueMultiplayerID)
                    masterTracker = farmer;
            }

            cachedMasterTracker = masterTracker;
        }
        
        /// <summary>Checks if the specified <paramref>farmer</paramref> should be tracked by this client.</summary>
        /// <returns><c>true</c>, if the player should be tracked, <c>false</c> otherwise.</returns>
        /// <param name="helper">Helper.</param>
        /// <param name="farmer">The farmer to be tracked.</param>
        public static bool ShouldTrack(IModHelper helper, Farmer farmer)
        {
            if (!Context.IsWorldReady)
                return false;

            if (farmer.IsLocalPlayer)
                return true;

            if (HasThisMod(helper, farmer))
                return false;

            return helper.GetMasterTracker() == Game1.player;
        }
        
        private static bool HasThisMod(IModHelper helper, Farmer farmer)
        {
            if (farmer.IsLocalPlayer)
                return true;

            IMultiplayerPeer? peer = helper.Multiplayer.GetConnectedPlayer(farmer.UniqueMultiplayerID);
            return peer != null && peer.HasSmapi && (peer.GetMod(helper.ModContent.ModID) != null);
        }
    }
}
