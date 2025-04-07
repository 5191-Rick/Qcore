using System;
using System.Collections.Generic;

namespace QCore.Database;

public partial class Queue
{
    public int Id { get; set; }

    public string QueueNumber { get; set; } = null!;
}
