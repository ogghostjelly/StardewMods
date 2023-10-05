using StardewValley;
using System;
using StardewModdingAPI.Utilities;
using Newtonsoft.Json;


namespace OGJTransactions.Framework.Models
{
    /// <summary>
    /// StardewModdingAPI.Utilities.SDate but includes timeOfDay and gameTimeInterval.
    /// Works on Stardew Valley time.
    /// </summary>
    public class SDateTime : SDate
    {
        public const int MillisecondsPerInterval = 7000;
        public const int IntervalLengthInMins = 10;

        public int timeOfDay;
        public int gameTimeInterval;


        public SDateTime()
            : base(1, "spring")
        {
        }

        public SDateTime(int day, string season, int _timeOfDay, int _gameTimeInterval = 0) : base(day, season)
        {
            timeOfDay = _timeOfDay;
            gameTimeInterval = _gameTimeInterval;
        }

        public SDateTime(int day, string season, int year, int _timeOfDay, int _gameTimeInterval = 0) : base(day, season, year)
        {
            timeOfDay = _timeOfDay;
            gameTimeInterval = _gameTimeInterval;
        }


        /// <summary>
        /// Get an SDateTime from an SDate.
        /// </summary>
        /// <returns>The ate time from SD ate.</returns>
        /// <param name="sdate">Sdate.</param>
        private static SDateTime SDateTimeFromSDate(SDate sdate)
        {
            // hack serialize the SDate and deserialize it as an SDateTime to convert it.
            return JsonConvert.DeserializeObject<SDateTime>(JsonConvert.SerializeObject(sdate));
        }

        /// <summary>
        /// Get the current time as an SDateTime.
        /// </summary>
        /// <returns>The now.</returns>
        public static new SDateTime Now()
        {
            SDateTime sdatetime = SDateTimeFromSDate(SDate.Now());
            sdatetime.timeOfDay = Game1.timeOfDay;
            sdatetime.gameTimeInterval = Game1.gameTimeInterval;
            return sdatetime;
        }
        
        public static SDateTime From(WorldDate date, int _timeOfDay, int _gameTimeInterval = 0)
        {
            SDateTime sdatetime = SDateTimeFromSDate(SDate.From(date));
            sdatetime.timeOfDay = _timeOfDay;
            sdatetime.gameTimeInterval = _gameTimeInterval;
            return sdatetime;
        }
        
        public static SDateTime FromDaysSinceStart(int daysSinceStart, int _timeOfDay, int _gameTimeInterval = 0)
        {
            SDateTime sdatetime = SDateTimeFromSDate(SDate.FromDaysSinceStart(daysSinceStart));
            sdatetime.timeOfDay = _timeOfDay;
            sdatetime.gameTimeInterval = _gameTimeInterval;
            return sdatetime;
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
}