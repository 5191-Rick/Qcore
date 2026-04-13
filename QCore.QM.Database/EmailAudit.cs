using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QCore.QM.Database;

public partial class EmailAudit: NotificationAuditBase
{
    public static EmailAudit CreateInstance(string desc, 
                    AuditTypeEnum auditType, 
                    INodaClock clock,
                    string content,
                    bool messageSent,

                    string toList,
                    string? ccList,
                    string? bccList,
                    string title
                    //int templateId
                    )
    {
        EmailAudit audit = new EmailAudit();

        AuditBase.SetBaseValues(audit, clock, desc, auditType);
        NotificationAuditBase.SetNotificationValues(audit, content, messageSent);

        audit.ToList = toList;
        audit.CcList = ccList;
        audit.BccList = bccList;
        audit.Title = title;
        //audit.TemplateId = templateId;

        return audit;
    }

    public string ToList { get; set; } = null!;
    public string? CcList { get; set; } = null!;
    public string? BccList { get; set; } = null!;
    public string Title { get; set; } = null!;

    //public int TemplateId { get; set; }

}
