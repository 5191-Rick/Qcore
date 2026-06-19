package com.evantek.api;

public class QServiceEvantek {
    public int WaitingCount;
    public String Name;
    public String Guid;

    public String toString() {
        return "Guid: " + Guid + "\n"
                + "Name: " + Name + "\n"
                + "Waiting Count: " + WaitingCount + "\n";
    }
}
