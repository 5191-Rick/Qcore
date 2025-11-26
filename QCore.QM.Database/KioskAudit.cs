using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class KioskAudit: AuditBase
{
    public static KioskAudit CreateInstance(string desc, 
                    AuditTypeEnum auditType, 
                    INodaClock clock, 
                    Kiosk kiosk, 
                    KioskTypeEnum kioskType)
    {
        KioskAudit audit = new KioskAudit();

        AuditBase.SetBaseValues(audit, clock, desc, auditType);

        audit.KioskId = kiosk.Id;
        audit.KioskTypeId = (int)kioskType;

        return audit;
    }

    public int KioskId { get; set; }
    public int KioskTypeId { get; set; }
    public virtual Kiosk Kiosk { get; set; } = null!;
    public virtual KioskType KioskType { get; set; } = null!;
}
