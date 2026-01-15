using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.Common
{
    public enum QueueStatusEnum
    {
        Waiting = 1,
        Serving = 2,
        Ended = 3,
        Missed = 4,
        Stored = 5,
    }

    //This is important for knowing how to calculate
    //Waiting/Serving times via Queue Journeys
    public enum QueueStatusTypeEnum
    {
        QueueIsWaiting = 1,
        QueueIsServing = 2,
        QueueIsCompleted = 3
    }

    public enum QueueJourneyActionEnum
    {
        Create = 1,
        Call = 2,
        End = 3,
        Miss = 4,
        Store = 5,
        Transfer = 6,
        Reactivate = 7,
    }

    public enum ServerConfigEnum
    {
        ArchivingTime = 1,
        EndOutstandingQueuesTime = 2
    }

    public enum AuditTypeEnum
    {
        Login = 1,
        Access = 2,
        Create = 3,
        Modify = 4,
        Delete = 5,
        CreationData = 6,
        ModificationData = 7,
        Verify = 8,


        SendSms = 100,
        SendEmail = 101,
    }

    public enum ModuleEnum
    {
        Login = 1,
        ServicePoint = 2,
        Configuration = 3,
        Greeter = 4,
        Report = 5,
        Display = 6,
        DisplayVideo = 7,
        Appointment = 8,
    }

    public enum KioskTypeEnum
    {
        PhysicalKiosk = 1,
        EKiosk = 2,
        AndroidMachineKiosk = 3,
    }


    public enum QueueReportTypeEnum
    {
        WaitingTime = 1,
        ServingTime = 2,
    }

    public enum NotificationTypeEnum
    {
        Email = 1,
        SMS = 2,
        Push = 3,
    }

    public enum RegisterAppointmentStatusTypeEnum
    {
        Created = 1,
        OtpVerified = 2,
        ServiceSelected = 3,
        TimeslotSelected = 4,

        AppointmentConfirmed 
    }

    public enum OtpMethodEnum
    {
        Email = 1,
        SMS = 2,
    }

    public enum OtpPurposeEnum
    {
        Appointment = 1,
    }
}
