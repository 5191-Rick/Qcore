using NodaTime;
using QCore.QM.Clock.Implementation;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Xml;

namespace QCore.QM.Database;

public abstract class NotificationAuditBase: AuditBase
{
    protected static void SetNotificationValues(NotificationAuditBase classToSet, string content, bool notificationSentSuccessfully)
    {
        classToSet.Content = content;
        classToSet.IsSent = notificationSentSuccessfully;
    }

    public string Content { get; set; } = null!;
    public bool IsSent { get; set; }
}
