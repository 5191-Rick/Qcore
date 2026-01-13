using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class SmsAudit: NotificationAuditBase
{
    public static SmsAudit CreateInstance(string desc, 
                    AuditTypeEnum auditType, 
                    INodaClock clock, 
                    string contact,
                    string content,
                    bool messageSent
                    //int templateId
                    )
    {
        SmsAudit audit = new SmsAudit();

        AuditBase.SetBaseValues(audit, clock, desc, auditType);
        NotificationAuditBase.SetNotificationValues(audit, content, messageSent);

        audit.Handphone = contact;
        //audit.TemplateId = templateId;

        return audit;
    }
    public string Handphone { get; set; } = null!;

    //public int TemplateId { get; set; }
}
