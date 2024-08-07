using StardewValley;
using System;
using StardewModdingAPI.Utilities;
//using Newtonsoft.Json;
using System.Xml.Serialization;

namespace OGJTransactions.Framework.Models
{
    /// <summary>
    /// <see cref="SDate"/> but includes timeOfDay and gameTimeInterval.
    /// Based on Stardew Valley's in-game time.
    /// </summary>
    //[JsonConverter(typeof(SDateTimeConverter))]
    [Serializable]
    public class SDateTime : SDate
    {
        public const int MillisecondsPerInterval = 7000;
        public const int IntervalLengthInMins = 10;

        public int timeOfDay;
        public int gameTimeInterval;

        //[JsonConstructor]
        public SDateTime()
            : base(1, "spring")
        {
        }

        public SDateTime(int day, Season season, int timeOfDay, int gameTimeInterval = 0) : base(day, season)
        {
            this.timeOfDay = timeOfDay;
            this.gameTimeInterval = gameTimeInterval;
        }

        public SDateTime(int day, string season, int year, int timeOfDay, int gameTimeInterval = 0) : base(day, season, year)
        {
            this.timeOfDay = timeOfDay;
            this.gameTimeInterval = gameTimeInterval;
        }

        /// <summary>
        /// Get the current time as an SDateTime.
        /// </summary>
        /// <returns>The now.</returns>
        public static new SDateTime Now()
        {
            return From(SDate.Now(), Game1.timeOfDay, Game1.gameTimeInterval);
        }

        public static SDateTime From(WorldDate date, int timeOfDay, int gameTimeInterval = 0)
        {
            return From(SDate.From(date), timeOfDay, gameTimeInterval);
        }

        public static SDateTime From(SDate date, int timeOfDay, int gameTimeInterval = 0)
        {
            return new SDateTime(date.Day, date.Season, timeOfDay, gameTimeInterval);
        }

        public static SDateTime FromDaysSinceStart(int daysSinceStart, int timeOfDay, int gameTimeInterval = 0)
        {
            return From(SDate.FromDaysSinceStart(daysSinceStart), timeOfDay, gameTimeInterval);
        }


        /// <summary>
        /// Returns the current time as a string
        /// e.g "6:34"
        /// </summary>
        /// <returns>The time string.</returns>
        public string ToTimeString()
        {
            string output = $"{timeOfDay + (int)((float)gameTimeInterval / MillisecondsPerInterval * IntervalLengthInMins)}";
            return output.Insert(output.Length - 2, ":");
        }

        public string ToShortLocaleString()
        {
            return base.ToLocaleString();
        }

        public string ToLocaleString()
        {
            return $"{this.ToShortLocaleString()} at {this.ToTimeString()}";
        }

        [Obsolete("Use From(WorldDate, int) instead.", true)]
        public static new SDateTime From(WorldDate date)
        {
#pragma warning disable RECS0083 // Shows NotImplementedException throws in the quick task bar
            throw new NotImplementedException();
#pragma warning restore RECS0083 // Shows NotImplementedException throws in the quick task bar
        }

        [Obsolete("Use FromDaysSinceStart(WorldDate, int) instead.", true)]
        public static new SDateTime FromDaysSinceStart(int daysSinceStart)
        {
#pragma warning disable RECS0083 // Shows NotImplementedException throws in the quick task bar
            throw new NotImplementedException();
#pragma warning restore RECS0083 // Shows NotImplementedException throws in the quick task bar
        }
    }

    /*public class SDateTimeConverter : JsonConverter
    {
        private class Data
        {
            public int DaysSinceStart;
            public int timeOfDay;
            public int gameTimeInterval;

            public Data()
            {
            }

            public Data(int daysSinceStart, int timeOfDay, int gameTimeInterval)
            {
                this.DaysSinceStart = daysSinceStart;
                this.timeOfDay = timeOfDay;
                this.gameTimeInterval = gameTimeInterval;
            }

            public Data(SDateTime date)
                : this(date.DaysSinceStart, date.timeOfDay, date.gameTimeInterval)
            {

            }

            public SDateTime ToSDateTime()
            {
                return SDateTime.FromDaysSinceStart(this.DaysSinceStart, this.timeOfDay, this.gameTimeInterval);
            }
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(SDateTime);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            return serializer.Deserialize<Data>(reader)?.ToSDateTime();
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value != null && value is SDateTime date ? new Data(date) : value);
        }
    }*/
}