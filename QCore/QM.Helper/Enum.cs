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
        Completed = 3,


        Not_Implemented,  //This should always be last in the list
    }
}
