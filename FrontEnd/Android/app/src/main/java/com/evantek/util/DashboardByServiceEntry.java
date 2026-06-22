package com.evantek.util;

/**
 * Created by Darshan on 12/9/2015.
 */
public class DashboardByServiceEntry {
    public final Integer ServiceID;
    public final String ServiceDescription;
    public final Integer PendingQueue;
    public final String LastCallQ;
    public final Integer CountersOpened;
    public final Integer AvgWaitTime;
    public final Integer LongestWaitTime;
    public final Integer AvgServiceTime;
    public final Integer LongestServiceTime;

    public DashboardByServiceEntry(Integer ServiceID, String ServiceDescription, Integer PendingQueue, String LastCallQ, Integer CountersOpened, Integer AvgWaitTime, Integer LongestWaitTime, Integer AvgServiceTime, Integer LongestServiceTime)
    {
        this.ServiceID = ServiceID;
        this.ServiceDescription = ServiceDescription;
        this.PendingQueue = PendingQueue;
        this.LastCallQ = LastCallQ;
        this.CountersOpened = CountersOpened;
        this.AvgWaitTime = AvgWaitTime;
        this.LongestWaitTime = LongestWaitTime;
        this.AvgServiceTime = AvgServiceTime;
        this.LongestServiceTime = LongestServiceTime;
    }
}
