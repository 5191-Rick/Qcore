using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QCore.QM.Helper
{
    public enum QueueStatusEnum
    {
        Waiting = 1,
        Serving = 2,
        Ended = 3,
        Missed = 4,
        Stored = 5,
        Transferred = 6,
        Reactivated = 7, 

        //Reserved enums for customizable statuses in the future
        CustomStatus1 = 101,
        CustomStatus2 = 102,
        CustomStatus3 = 103,
    }
}
