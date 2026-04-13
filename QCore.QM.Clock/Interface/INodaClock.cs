using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;

namespace QCore.QM.Clock.Interface
{
    public interface INodaClock
    {
        DateTimeZone TimeZone { get; }

        Instant Now { get; }

        LocalDateTime LocalNow { get; }

        Instant? ToInstant(LocalDateTime? local);
        Instant? ToInstant(DateTime localDatetime);

        LocalDateTime? ToLocal(Instant? instant);
    }
}
