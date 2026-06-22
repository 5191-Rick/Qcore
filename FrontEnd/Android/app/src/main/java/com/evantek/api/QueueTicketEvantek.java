package com.evantek.api;

import android.support.annotation.Nullable;

public class QueueTicketEvantek {
    public String Id;
    public String QueueNumber;
    public String CreateTime;
    @Nullable
    public String ServingTime;
    @Nullable
    public String EndTime;
    public int StatusId;
    public String StatusName;
    @Nullable
    public String ServicePointId;
    @Nullable
    public String ServicePointName;
    public QServiceEvantek Service;
//
//    public String toString(){
//        return "Queue Number: " + QueueNumber.toString()+"\n";
//    }
}
