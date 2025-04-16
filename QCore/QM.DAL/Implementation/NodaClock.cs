using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QCore.QM.Database;
using QCore.QM.DTO;
using QCore.QM.DAL.Interface;
using QCore.QM.Helper;
using Microsoft.EntityFrameworkCore.SqlServer.NodaTime.Extensions;
using NodaTime;
using NodaTime.Extensions;
using NodaTime.TimeZones;

namespace QCore.QM.DAL.Implementation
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
            TimeZone = DateTimeZoneProviders.Tzdb.GetZoneOrNull("Asia/Singapore");
        }

        public Instant Now
            => _clock.GetCurrentInstant();

        public LocalDateTime LocalNow
            => Now.InZone(TimeZone).LocalDateTime;

        public Instant? ToInstant(LocalDateTime? local)
            => local?.InZone(TimeZone, Resolvers.LenientResolver).ToInstant();

        public LocalDateTime? ToLocal(Instant? instant)
            => instant?.InZone(TimeZone).LocalDateTime;
    }
}
