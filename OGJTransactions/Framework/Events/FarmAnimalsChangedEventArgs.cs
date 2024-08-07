using System;
using System.Collections.Generic;
using StardewValley;

namespace OGJTransactions.Framework.Events
{
    public class FarmAnimalsChangedEventArgs : EventArgs
    {
        /// <summary>The location which changed.</summary>
        public readonly GameLocation Location;

        /// <summary>The animal added/removed to the location.</summary>
        public readonly FarmAnimal Animal;

        /// <summary>Wether the animal was added or removed.</summary>
        public readonly bool Added;

        /// <summary>Whether this is the location containing the local player.</summary>
        public bool IsCurrentLocation => Location == Game1.player?.currentLocation;

        public FarmAnimalsChangedEventArgs(
            GameLocation location,
            FarmAnimal animal,
            bool added)
        {
            this.Location = location;
            this.Animal = animal;
            this.Added = added;
        }

        public string ToDebugString() => $"Farm Animals Changed | {this.Location.Name} | {(this.Added ? "Added" : "Removed")} {this.Animal.Name}";
    }
}
