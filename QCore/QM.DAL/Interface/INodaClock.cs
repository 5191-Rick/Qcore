using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NodaTime;
using QCore.QM.DTO;

namespace QCore.QM.DAL.Interface
{
    public interface INodaClock
    {
        DateTimeZone TimeZone { get; }

        Instant Now { get; }

        LocalDateTime LocalNow { get; }

        Instant? ToInstant(LocalDateTime? local);

        LocalDateTime? ToLocal(Instant? instant);
    }
}
