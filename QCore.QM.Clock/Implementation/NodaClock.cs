using System;
using System.Linq;
using System.Threading.Tasks;
using QCore.QM.Clock.Interface;
using NodaTime;
using NodaTime.Extensions;
using NodaTime.TimeZones;

namespace QCore.QM.Clock.Implementation
{
    public class NodaClock : INodaClock
    {
        private readonly IClock _clock;

        public DateTimeZone TimeZone { get; private set; }

        public NodaClock()
            : this(SystemClock.Instance)
        {
        }

        public NodaClock(IClock clock)
        {
            _clock = clock;

            // TODO: Get the current users timezone here instead of hard coding it...
            //TimeZone = DateTimeZoneProviders.Tzdb.GetZoneOrNull("Asia/Singapore");
            TimeZone = DateTimeZoneProviders.Tzdb.GetZoneOrNull("Asia/Singapore");
        }

        public Instant Now
            => _clock.GetCurrentInstant();

        public LocalDateTime LocalNow
            => Now.InZone(TimeZone).LocalDateTime;

        public Instant? ToInstant(LocalDateTime? local)
            => local?.InZone(TimeZone, Resolvers.LenientResolver).ToInstant();

        public Instant? ToInstant(DateTime localDateTime)
        {
            var localTime = LocalDateTime.FromDateTime(localDateTime);
            var zonedTime = localTime.InZoneStrictly(TimeZone);
            return zonedTime.ToInstant();
        }

        public LocalDateTime? ToLocal(Instant? instant)
            => instant?.InZone(TimeZone).LocalDateTime;
    }

}
