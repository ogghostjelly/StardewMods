using StardewValley;
using StardewModdingAPI;


namespace OGJTransactions.Framework
{
    internal static class MasterTrackerUtils
    {
        private static bool hasSubscribed = false;
        private static Farmer cachedMasterTracker;

        public static Farmer MasterTracker(this IModHelper helper)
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

        private static void UpdateMasterTracker(IModHelper helper)
        {
            Farmer masterTracker = null;

            foreach (Farmer farmer in Game1.getOnlineFarmers())
            {
                if (!helper.HasThisMod(farmer))
                    continue;

                if (masterTracker == null)
                    masterTracker = farmer;

                if (farmer.UniqueMultiplayerID > masterTracker.UniqueMultiplayerID)
                    masterTracker = farmer;
            }

            cachedMasterTracker = masterTracker;
        }
    }

    internal static class TrackerUtils
    {
        public static bool ShouldTrack(this IModHelper helper, Farmer farmer)
        {
            if (!Context.IsWorldReady)
                return false;

            if (farmer.IsLocalPlayer)
                return true;

            if (helper.HasThisMod(farmer))
                return false;

            return helper.MasterTracker() == Game1.player;
        }

        public static bool HasThisMod(this IModHelper helper, Farmer farmer)
        {
            if (farmer.IsLocalPlayer)
                return true;

            IMultiplayerPeer peer = helper.Multiplayer.GetConnectedPlayer(farmer.UniqueMultiplayerID);
            return peer.HasSmapi && (peer.GetMod(helper.ModContent.ModID) != null);
        }
    }
}
