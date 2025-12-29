using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml;

namespace QCore.QM.Database;

public abstract class AuditBase
{
    protected static void SetBaseValues(AuditBase classToSet, INodaClock clock, string desc, AuditTypeEnum auditType)
    {
        classToSet.Description = desc;
        classToSet.AuditTypeId = (int)auditType;
        classToSet.TimestampUTC = clock.Now;
    }

    public void SetTrackingGuid(Guid trackingGuid)
    {
        TrackingGuid = trackingGuid;
    }

    public int Id { get; set; }
    public Guid Guid { get; set; }
    public Instant TimestampUTC { get; set; }
    public string Description { get; set; } = null!;
    public int AuditTypeId { get; set; }
    public virtual AuditType AuditType { get; set; } = null!;
    public Guid? TrackingGuid { get; set; }
}
