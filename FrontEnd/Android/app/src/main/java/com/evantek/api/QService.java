package com.evantek.api;

public class QService {
    public boolean IsGetName;
    public boolean IsDeviceNumber;
    public int WaitingCount;
    public boolean IsServiceClose;
    public String Name;
    public String Id;

    public String toString() {
        return "Qservice Id: " + Id + "\n"
                + "Name: " + Name + "\n"
                + "Waiting Count: " + WaitingCount + "\n";
    }
}
