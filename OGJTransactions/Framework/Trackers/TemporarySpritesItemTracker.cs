using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace OGJTransactions.Framework.Trackers
{
    public class TemporarySpritesItemEventArgs : TrackerEventArgs
    {
        public readonly string locationId;
        public readonly string itemId;

        public TemporarySpritesItemEventArgs(string locationId, string itemId)
        {
            this.locationId = locationId;
            this.itemId = itemId;
        }

        public override string ToDebugString()
        {
            return $"Item '{this.itemId}' displayed at '{this.locationId}'";
        }
    }

    /// <summary>
    /// Fires every frame as long as the given itemId sprite is in the location.temporarySprites array,
    /// basically if that item is being displayed at the given location then fire every frame.
    /// </summary>
    public class TemporarySpritesItemTracker : Tracker<TemporarySpritesItemEventArgs>
    {
        private readonly List<GameLocation> locations = new List<GameLocation>();
        private readonly string[] locationIds;
        private readonly string[] itemIds;

        public TemporarySpritesItemTracker(IModHelper Helper, IMonitor Monitor, string[] locationIds, string[] itemIds) : base(Helper, Monitor)
        {
            this.locationIds = locationIds;
            this.itemIds = itemIds;
            
            Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
            Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e) {
            this.locations.Clear();

            foreach (string locationId in this.locationIds)
            {
                GameLocation location = Game1.getLocationFromName(locationId);
                if (location == null) {
                    Monitor.Log($"Couldn't find location '{locationId}'", LogLevel.Warn);
                    continue;
                }

                this.locations.Add(location);
            }
        }

        private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
        {
            foreach (GameLocation location in this.locations) {
                foreach (TemporaryAnimatedSprite sprite in location.temporarySprites)
                {
                    if (sprite == null) {
                        continue;
                    }

                    foreach (string itemId in this.itemIds) {
                        var itemData = ItemRegistry.GetDataOrErrorItem(itemId);
                        if (sprite.textureName == itemData.TextureName && sprite.sourceRect == itemData.GetSourceRect()) {
                            OnFired(new TemporarySpritesItemEventArgs(location.NameOrUniqueName, itemId));
                        }
                    }
                }
            }
        }
    }
}