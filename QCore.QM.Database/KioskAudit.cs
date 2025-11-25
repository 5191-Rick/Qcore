using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class KioskAudit: AuditBase
{
    public int KioskId { get; set; }
    public int KioskTypeId { get; set; }
    public virtual Kiosk Kiosk { get; set; } = null!;
    public virtual KioskType KioskType { get; set; } = null!;
}
