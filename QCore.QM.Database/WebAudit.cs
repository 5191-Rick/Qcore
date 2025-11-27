using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class WebAudit: AuditBase
{
    public static WebAudit CreateInstance(string desc, 
                    AuditTypeEnum auditType, 
                    INodaClock clock, 
                    ModuleEnum module, 
                    User? user)
    {
        WebAudit audit = new WebAudit();

        AuditBase.SetBaseValues(audit, clock, desc, auditType);

        audit.ModuleId = (int)module;
        audit.UserId = user?.Id;

        return audit;
    }

    public int ModuleId { get; set; }
    public int? UserId { get; set; }
    public virtual Module Module { get; set; } = null!;
    public virtual User? User { get; set; } = null!;
}
