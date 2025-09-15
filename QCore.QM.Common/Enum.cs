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
        ArchivingTime = 1
    }
}
