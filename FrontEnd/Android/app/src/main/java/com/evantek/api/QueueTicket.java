package com.evantek.api;

public class QueueTicket {
    public String Id;
    public String QueueNumber;
    public String ServiceName;
    public String CounterName;
    public String QueueTicketMessage;
    public String QueueStatus;
    public int Person;
    public boolean IsAppointment;
    public boolean IsActivate;
    public boolean IsSuccess;
    public String ErrorText;
    public String toString(){
        return "Queue Number: " + QueueNumber.toString()+"\n";
    }
}
